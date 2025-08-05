import pandas as pd
import requests
from flask import Flask, jsonify
from sklearn.feature_extraction.text import TfidfVectorizer
from sklearn.metrics.pairwise import cosine_similarity
from sklearn.preprocessing import MinMaxScaler
import numpy as np
import sqlite3
import warnings
import os
from dotenv import load_dotenv

import logging
from flask_caching import Cache
import joblib
from collections import defaultdict

# Configure logging
load_dotenv()
logging.basicConfig(level=logging.DEBUG)
logger = logging.getLogger(__name__)

# SSL sertifika uyarılarını bastır
warnings.filterwarnings("ignore", message="Unverified HTTPS request")

# Flask ve Cache yapılandırması
app = Flask(__name__)
cache = Cache(app, config={'CACHE_TYPE': 'simple'})

# Konfigürasyon
DOTNET_API_BASE_URL = os.getenv("DOTNET_API_BASE_URL")
INTERNAL_API_KEY = os.getenv("INTERNAL_API_KEY")
DB_FILE = os.getenv("DB_FILE")
MODEL_FILE = os.getenv("MODEL_FILE")
CACHE_TIMEOUT = 3600  # 1 saat

# Global değişkenler
movies_df = None
ratings_df = None
tfidf_matrix = None
tfidf_vectorizer = None  # TfidfVectorizer'ı global olarak tanımla
scaler = MinMaxScaler()  # MinMaxScaler'ı global olarak tanımla

# Genre ağırlıkları (kullanıcı tercihlerine göre)
GENRE_WEIGHTS = {
    'Drama': 1,  # Düşük ağırlık
    'Science Fiction': 1.5,  # Yüksek ağırlık
    'Fantasy': 1.5,  # Yüksek ağırlık
    'Action': 1.2,  # Yüksek ağırlık
    'Adventure': 1.2,  # Yüksek ağırlık
    'Superhero': 1.5,  # Yüksek ağırlık
}

def get_recommendation_reason(movie_data, user_ratings, similarity_score):
    """Bir film için öneri sebebini belirler."""
    global tfidf_vectorizer  # Global değişkeni kullan
    reasons = []
    
    # Benzerlik skoru yüksekse
    if similarity_score > 0.3:
        liked_movies = [m for m in user_ratings if m['ratingValue'] >= 7]
        if liked_movies:
            similar_movie = max(liked_movies, key=lambda x: 
                cosine_similarity(
                    tfidf_vectorizer.transform([movies_df.loc[movies_df['filmId'] == x['movieId'], 'combined_features'].iloc[0]]),
                    tfidf_vectorizer.transform([movie_data['combined_features']])
                )[0][0]
            )
            reasons.append(f"'{movies_df.loc[movies_df['filmId'] == similar_movie['movieId'], 'baslik'].iloc[0]}' filmine benzer öğeler içeriyor")
    
    # Tür bazlı benzerlik
    movie_genres = set(movie_data['genres'].split(', '))
    liked_genres = defaultdict(int)
    for rating in user_ratings:
        if rating['ratingValue'] >= 7:
            movie = movies_df.loc[movies_df['filmId'] == rating['movieId']]
            if not movie.empty:
                for genre in movie['genres'].iloc[0].split(', '):
                    liked_genres[genre] += 1
    
    top_genres = sorted(liked_genres.items(), key=lambda x: x[1], reverse=True)[:2]
    matching_genres = [genre for genre, _ in top_genres if genre in movie_genres]
    if matching_genres:
        reasons.append(f"Sevdiğiniz {', '.join(matching_genres)} türlerinde")
    
    # Oyuncu/yönetmen benzerliği
    if movie_data['cast']:
        for rating in user_ratings:
            if rating['ratingValue'] >= 7:
                liked_movie = movies_df.loc[movies_df['filmId'] == rating['movieId']]
                if not liked_movie.empty and liked_movie['cast'].iloc[0]:
                    common_cast = set(movie_data['cast'].split(', ')) & set(liked_movie['cast'].iloc[0].split(', '))
                    if common_cast:
                        reasons.append(f"{next(iter(common_cast))} bu filmde de rol alıyor")
                        break
    
    if not reasons:
        reasons.append("Genel izleme tercihlerinize uygun")
    
    return " ve ".join(reasons)

def fetch_and_prepare_data():
    """Veriyi hazırlar ve modeli disk/cache'den yükler veya yeniden oluşturur."""
    global movies_df, ratings_df, tfidf_matrix, tfidf_vectorizer

    logger.info("--- Veri Hazırlık Süreci Başlatılıyor ---")

    try:
        # Model ve veriyi diskten yüklemeyi dene
        try:
            saved_data = joblib.load(MODEL_FILE)
            movies_df = saved_data['movies_df']
            tfidf_matrix = saved_data['tfidf_matrix']
            tfidf_vectorizer = saved_data['tfidf_vectorizer']
            logger.info("Model diskten başarıyla yüklendi.")
        except:
            logger.info("Model diskten yüklenemedi, yeni model oluşturuluyor...")
            # Veritabanından yükle
            conn = sqlite3.connect(DB_FILE)
            movies_df = pd.read_sql_query("SELECT * FROM Movies", conn)
            conn.close()
            logger.info(f"[BAŞARILI] Yerel veritabanından {len(movies_df)} film çekildi.")

            # Veriyi işle
            movies_df['ozet'] = movies_df['ozet'].fillna('')
            movies_df['genres'] = movies_df['genres'].fillna('')
            movies_df['cast'] = movies_df['cast'].fillna('')
            movies_df['baslik'] = movies_df['baslik'].fillna('')
            
            movies_df['combined_features'] = movies_df['ozet'] + ' ' + movies_df['genres'] + ' ' + movies_df['cast']
            
            # TF-IDF matrisini oluştur
            tfidf_vectorizer = TfidfVectorizer(stop_words='english')
            tfidf_matrix = tfidf_vectorizer.fit_transform(movies_df['combined_features'])
            
            # Modeli diske kaydet
            joblib.dump({
                'movies_df': movies_df,
                'tfidf_matrix': tfidf_matrix,
                'tfidf_vectorizer': tfidf_vectorizer
            }, MODEL_FILE)
            logger.info("Model diske kaydedildi.")

        # Kullanıcı puanlarını API'den çek
        url = f"{DOTNET_API_BASE_URL}/dataexport/training-set"
        headers = {"X-API-KEY": INTERNAL_API_KEY}
        response = requests.get(f"{DOTNET_API_BASE_URL}/dataexport/training-set",
                        headers={"X-API-KEY": INTERNAL_API_KEY},
                        verify=False, timeout=15)
        response.raise_for_status()
        data = response.json()
        ratings_df = pd.DataFrame(data['ratings'])
        logger.info(f"[BAŞARILI] .NET API'sinden {len(ratings_df)} adet kullanıcı puanı çekildi.")

        # Normalize edilmiş puanları hesapla
        movies_df['norm_imdb_puan'] = scaler.fit_transform(movies_df[['ortalamaPuan']])
        movies_df['norm_vote_count'] = scaler.fit_transform(movies_df[['voteCount']])
        
        logger.info(f"--- Veri Hazırlığı Tamamlandı: {len(movies_df)} film ve {len(ratings_df)} puan işlendi. ---")
    except Exception as e:
        logger.error(f"Veri hazırlama sırasında hata: {e}")
        raise

@app.route('/recommendations/<int:user_id>', methods=['GET'])
def recommend(user_id):
    if movies_df is None or tfidf_matrix is None:
        return jsonify({"error": "Model henüz hazır değil. Lütfen birkaç saniye sonra tekrar deneyin."}), 503

    logger.info(f"\n--- {user_id} ID'li Kullanıcı İçin Öneri İsteği Alındı ---")
    
    user_ratings = ratings_df[ratings_df['userId'] == user_id]
    
    if user_ratings.empty:
        logger.info("Kullanıcının puanı bulunamadı. Genel popüler filmler önerilecek.")
        movies_df['popularity_score'] = movies_df['norm_imdb_puan'] * 0.7 + movies_df['norm_vote_count'] * 0.3
        top_movies = movies_df.sort_values('popularity_score', ascending=False).head(20)
        recommendations = []
        for _, movie in top_movies.iterrows():
            recommendations.append({
                'movieId': int(movie['filmId']),  # filmId kullan
                'reason': "Yüksek puan almış popüler bir film"
            })
        return jsonify(recommendations)

    # Tür analizi
    liked_genres = defaultdict(int)
    disliked_genres = defaultdict(int)
    
    # İzlenen filmleri çıkar (filmId kullanarak)
    rated_movie_ids = []
    disliked_movie_ids = []  # Dislike edilen filmler için ayrı liste
    valid_ratings_count = 0
    user_profile = np.zeros(tfidf_matrix.shape[1])

    for _, rating in user_ratings.iterrows():
        # Film ID'sini kontrol et (filmId ile eşleştir)
        matching_movies = movies_df[movies_df['filmId'] == rating['movieId']]
        if matching_movies.empty:
            logger.warning(f"Film bulunamadı - TMDb ID: {rating['movieId']}")
            continue

        movie = matching_movies.iloc[0]
        movie_idx = matching_movies.index[0]
        rated_movie_ids.append(movie['filmId'])
        
        # Dislike edilen filmleri ayrı listeye ekle
        rating_value = float(rating['ratingValue'])
        if rating_value <= 3:
            disliked_movie_ids.append(movie['filmId'])
        
        valid_ratings_count += 1

        # Tür analizini yap
        genres = movie['genres'].split(', ')
        
        if rating_value >= 7:
            for genre in genres:
                liked_genres[genre] += 1
        elif rating_value <= 3:  # Dislike için daha düşük eşik
            for genre in genres:
                disliked_genres[genre] += 1

        # Kullanıcı profilini güncelle (dislike edilen filmler için daha güçlü negatif ağırlık)
        if rating_value <= 3:
            # Dislike edilen filmler için çok güçlü negatif ağırlık
            weight = -1.0  # Daha güçlü negatif etki
        else:
            weight = (rating_value - 5.5) / 4.5
            
        genre_weight = max([GENRE_WEIGHTS.get(genre, 1.0) for genre in genres])
        user_profile += tfidf_matrix[movie_idx].toarray()[0] * weight * genre_weight

    # İzlenmemiş ve dislike edilmemiş filmleri seç
    unrated_movies = movies_df[~movies_df['filmId'].isin(rated_movie_ids)]
    # Dislike edilen filmleri de çıkar (daha katı filtreleme)
    unrated_movies = unrated_movies[~unrated_movies['filmId'].isin(disliked_movie_ids)]
    
    # Dislike edilen türlerdeki filmleri de azalt
    if disliked_genres:
        for genre in disliked_genres:
            # Dislike edilen türdeki filmlerin skorunu düşür (regex=False ile güvenli arama)
            try:
                genre_mask = unrated_movies['genres'].str.contains(genre, na=False, regex=False)
                if genre_mask.any():
                    logger.info(f"Dislike edilen tür '{genre}' için {genre_mask.sum()} film bulundu")
            except Exception as e:
                logger.warning(f"Tür '{genre}' için arama yapılırken hata: {e}")
                continue
    unrated_indices = unrated_movies.index

    # Eğer hiç geçerli puan bulunamazsa, popüler filmleri öner
    if valid_ratings_count == 0:
        logger.info("Kullanıcının puanladığı filmler veritabanında bulunamadı. Genel popüler filmler önerilecek.")
        movies_df['popularity_score'] = movies_df['norm_imdb_puan'] * 0.7 + movies_df['norm_vote_count'] * 0.3
        top_movies = unrated_movies.sort_values('popularity_score', ascending=False).head(20)
        recommendations = []
        for _, movie in top_movies.iterrows():
            recommendations.append({
                'movieId': int(movie['filmId']),  # filmId kullan
                'reason': "Yüksek puan almış popüler bir film"
            })
        return jsonify(recommendations)

    # Benzerlik skorlarını hesapla
    user_profile = user_profile.reshape(1, -1)
    similarity_scores = cosine_similarity(user_profile, tfidf_matrix[unrated_indices]).flatten()
    
    # Nihai skoru hesapla
    recommendations = []
    for idx, score in enumerate(similarity_scores):
        movie = unrated_movies.iloc[idx]
        
        # Tür ağırlıklarını uygula
        movie_genres = movie['genres'].split(', ')
        genre_weight = max([GENRE_WEIGHTS.get(genre, 1.0) for genre in movie_genres])
        
        # Tür eşleşme skoru (0-1 arası) - dislike edilen türleri de hesaba kat
        matching_liked_genres = [g for g in movie_genres if g in liked_genres]
        matching_disliked_genres = [g for g in movie_genres if g in disliked_genres]
        
        # Dislike edilen türler varsa skoru düşür (daha esnek)
        genre_match_score = len(matching_liked_genres) / len(movie_genres) if movie_genres else 0
        if matching_disliked_genres:
            # Dislike edilen türler varsa skoru %50 azalt (daha esnek)
            genre_match_score *= 0.5
        
        # IMDb kalite skoru (0-1 arası)
        imdb_score = float(movie['norm_imdb_puan'])
        vote_score = float(movie['norm_vote_count'])
        quality_score = imdb_score * 0.1 + vote_score * 0.1  # IMDb'nin etkisini azalttık
        
        # Benzerlik skoru (-1 ile 1 arası)
        similarity_score = float(score)
        
        # Nihai skor hesaplama (IMDb etkisini azalttık, tür etkisini artırdık)
        final_score = (
            similarity_score * 0.3 +           # Benzerlik: %30
            genre_match_score * 0.6 +         # Tür eşleşmesi: %60 (artırıldı)
            quality_score * 0.1               # IMDb kalitesi: %10 (azaltıldı)
        ) * genre_weight                      # Tür ağırlığı çarpanı

        recommendations.append({
            'index': int(idx),
            'movieId': int(movie['filmId']),  # filmId kullan
            'score': float(final_score),
            'similarity': float(similarity_score),
            'quality': float(quality_score),
            'genre_match': float(genre_match_score),
            'movie_data': movie.to_dict()
        })

    # En iyi 100 öneriyi seç (daha fazla çeşitlilik için)
    recommendations.sort(key=lambda x: x['score'], reverse=True)
    top_recommendations = recommendations[:100]
    
    # Eğer çok az öneri varsa, popüler filmleri de ekle
    if len(top_recommendations) < 10:
        logger.info("Çok az öneri bulundu, popüler filmler de ekleniyor...")
        # Popüler filmleri hesapla
        unrated_movies['popularity_score'] = unrated_movies['norm_imdb_puan'] * 0.7 + unrated_movies['norm_vote_count'] * 0.3
        popular_movies = unrated_movies.sort_values('popularity_score', ascending=False).head(20)
        
        # Popüler filmleri önerilere ekle
        for _, movie in popular_movies.iterrows():
            if movie['filmId'] not in [rec['movieId'] for rec in top_recommendations]:
                top_recommendations.append({
                    'index': -1,  # Özel index
                    'movieId': int(movie['filmId']),
                    'score': 0.1,  # Düşük skor
                    'similarity': 0.0,
                    'quality': float(movie['norm_imdb_puan']),
                    'genre_match': 0.0,
                    'movie_data': movie.to_dict()
                })

    # Detaylı rapor
    logger.info("\n" + "="*50)
    logger.info("KULLANICI PROFİLİ VE ÖNERİ RAPORU")
    logger.info("="*50)
    logger.info(f"Kullanıcı ID: {user_id}")
    logger.info(f"Toplam Puan Sayısı: {len(user_ratings)}")
    logger.info(f"İşlenen Puan Sayısı: {valid_ratings_count}")
    
    # İzlenen filmlerin detaylı analizi
    logger.info("\n" + "="*50)
    logger.info("İZLENEN FİLMLER")
    logger.info("="*50)
    
    # Puan dağılımı
    rating_distribution = user_ratings['ratingValue'].value_counts().sort_index()
    logger.info("\nPuan Dağılımı:")
    for rating, count in rating_distribution.items():
        percentage = (count / len(user_ratings)) * 100
        stars = "★" * int(float(rating))
        logger.info(f"{stars} ({rating}/10): {count} film (%{percentage:.1f})")
    
    logger.info("\nİzlenen Filmler Detayı:")
    for _, rating in user_ratings.iterrows():
        matching_movies = movies_df[movies_df['filmId'] == rating['movieId']]  # filmId ile eşleştir
        if not matching_movies.empty:
            movie = matching_movies.iloc[0]
            stars = "★" * int(float(rating['ratingValue']))
            logger.info(f"\n{movie['baslik']}")
            logger.info(f"Kullanıcı Puanı: {stars} ({float(rating['ratingValue'])}/10)")
            logger.info(f"IMDb Puanı: {float(movie['ortalamaPuan'])}/10 ({int(movie['voteCount'])} oy)")
            logger.info(f"Türler: {movie['genres']}")
            if movie['director']:
                logger.info(f"Yönetmen: {movie['director']}")
    
    # Tür analizi raporu
    logger.info("\n" + "="*50)
    logger.info("TÜR ANALİZİ")
    logger.info("="*50)
    
    if liked_genres:
        logger.info("\nSevilen Türler:")
        for genre, count in sorted(liked_genres.items(), key=lambda x: x[1], reverse=True):
            percentage = (count / valid_ratings_count) * 100
            logger.info(f"★ {genre}: %{percentage:.1f} ({count} filmde)")
    
    if disliked_genres:
        logger.info("\nSevilmeyen Türler:")
        for genre, count in sorted(disliked_genres.items(), key=lambda x: x[1], reverse=True):
            percentage = (count / valid_ratings_count) * 100
            logger.info(f"✗ {genre}: %{percentage:.1f} ({count} filmde)")
    
    # Öneri özeti
    logger.info("\n" + "="*50)
    logger.info("ÖNERİ ÖZETİ")
    logger.info("="*50)
    logger.info(f"İzlenen Film Sayısı: {len(rated_movie_ids)}")
    logger.info(f"Dislike Edilen Film Sayısı: {len(disliked_movie_ids)}")
    logger.info(f"Öneri Havuzu: {len(unrated_movies)} film")
    logger.info(f"Seçilen Öneri Sayısı: {len(top_recommendations)}")
    
    # Önerilen filmler
    logger.info("\n" + "="*50)
    logger.info("ÖNERİLEN FİLMLER")
    logger.info("="*50)
    
    result = []
    for rank, rec in enumerate(top_recommendations, 1):
        movie = unrated_movies.iloc[rec['index']]
        
        # Skorları yüzdeye çevir
        similarity_percentage = (rec['similarity'] + 1) / 2 * 100  # -1,1 aralığından 0-100'e
        quality_percentage = rec['quality'] * 100
        genre_match_percentage = rec['genre_match'] * 100
        final_score_percentage = (rec['score'] + 1) / 2 * 100
        
        # Film türlerini al
        movie_genres = movie['genres'].split(', ')
        matching_liked_genres = [g for g in movie_genres if g in liked_genres]
        
        reason = get_recommendation_reason(rec['movie_data'], user_ratings.to_dict('records'), rec['similarity'])
        
        # Skor yıldızları
        similarity_stars = "★" * int(similarity_percentage / 20)  # 20'ye bölerek 5 yıldız sistemine çevir
        quality_stars = "★" * int(quality_percentage / 20)
        genre_match_stars = "★" * int(genre_match_percentage / 20)
        final_stars = "★" * int(final_score_percentage / 20)
        
        logger.info(f"\n{rank}. {movie['baslik']}")
        logger.info(f"Benzerlik Skoru  : {similarity_stars} (%{similarity_percentage:.1f})")
        logger.info(f"Tür Eşleşmesi    : {genre_match_stars} (%{genre_match_percentage:.1f})")
        logger.info(f"IMDb Kalitesi    : {quality_stars} (%{quality_percentage:.1f})")
        logger.info(f"Nihai Skor       : {final_stars} (%{final_score_percentage:.1f})")
        logger.info(f"IMDb             : {float(movie['ortalamaPuan'])}/10 ({int(movie['voteCount'])} oy)")
        logger.info(f"Eşleşen Türler   : {', '.join(matching_liked_genres)}")
        logger.info(f"Öneri Sebebi     : {reason}")
        logger.info(f"Türler           : {movie['genres']}")
        if movie['director']:
            logger.info(f"Yönetmen         : {movie['director']}")
        
        result.append({
            'movieId': int(movie['filmId']),  # filmId kullan
            'reason': reason,
            'similarity': f"%{similarity_percentage:.1f}",
            'genreMatch': f"%{genre_match_percentage:.1f}",
            'quality': f"%{quality_percentage:.1f}",
            'finalScore': f"%{final_score_percentage:.1f}",
            'matchingGenres': matching_liked_genres,
            'imdbRating': f"{float(movie['ortalamaPuan'])}/10",
            'voteCount': int(movie['voteCount'])
        })
    
    logger.info("\n" + "="*50)
    logger.info("RAPOR SONU")
    logger.info("="*50 + "\n")
    return jsonify(result)

if __name__ == '__main__':
    # Sunucu başlamadan önce veriyi hazırla
    fetch_and_prepare_data()
    # Flask sunucusunu başlat
    logger.info("Flask sunucusu başlatılıyor...")
    app.run(host='0.0.0.0', port=5001, debug=True)
