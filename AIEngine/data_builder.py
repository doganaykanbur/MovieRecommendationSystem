import pandas as pd
import requests
import sqlite3
import time
from tqdm import tqdm
import warnings
import os
from dotenv import load_dotenv

# .env dosyasını yükle
load_dotenv()

# SSL sertifika uyarılarını bastır (sadece geliştirme ortamı için)
warnings.filterwarnings("ignore", message="Unverified HTTPS request")

# --- KONFİGÜRASYON ---
TMDB_API_KEY = os.getenv("TMDB_API_KEY")
DB_FILE = os.getenv("DB_FILE", "movies.db")
PAGES_TO_FETCH = int(os.getenv("PAGES_TO_FETCH", 200))
MIN_VOTE_COUNT = int(os.getenv("MIN_VOTE_COUNT", 500))

def get_movie_details(movie_id):
    """Verilen film ID'si için TMDb'den detayları (özellikle oyuncu/yönetmen) çeker."""
    url = f"https://api.themoviedb.org/3/movie/{movie_id}?api_key={TMDB_API_KEY}&language=tr-TR&append_to_response=credits"
    try:
        # DÜZELTME: verify=False parametresi eklendi
        response = requests.get(url, verify=False)
        response.raise_for_status()
        data = response.json()
        
        cast = [c['name'] for c in data['credits']['cast'][:10]]
        crew = data['credits']['crew']
        director = next((c['name']for c in crew if c['job'] == 'Director'), None)

        return ' '.join(cast), director
    except requests.RequestException:
        return "", None

def fetch_top_movies():
    """TMDb'nin /discover endpoint'ini kullanarak en iyi filmleri çeker."""
    print("TMDb'den en iyi filmler çekiliyor...")
    all_movies = []
    
    for page in tqdm(range(1, PAGES_TO_FETCH + 1), desc="Sayfalar taranıyor"):
        url = (
            f"https://api.themoviedb.org/3/discover/movie?"
            f"api_key={TMDB_API_KEY}&language=tr-TR&sort_by=vote_average.desc"
            f"&vote_count.gte={MIN_VOTE_COUNT}&page={page}"
        )
        
        try:
            # DÜZELTME: verify=False parametresi eklendi
            response = requests.get(url, verify=False)
            response.raise_for_status()
            data = response.json()
            if data['results']:
                all_movies.extend(data['results'])
            else:
                print("Daha fazla sonuç bulunamadı, döngü sonlandırılıyor.")
                break
        except requests.RequestException as e:
            print(f"Sayfa {page} çekilirken hata oluştu: {e}")
        
        time.sleep(0.2)

    return all_movies

def create_database(movies_list):
    """Çekilen film listesinden bir veritabanı oluşturur."""
    if not movies_list:
        print("Çekilecek film bulunamadı. Veritabanı oluşturma işlemi atlanıyor.")
        return

    print(f"\nToplam {len(movies_list)} film bulundu. Veritabanı oluşturuluyor...")
    
    df = pd.DataFrame(movies_list)
    
    df = df[['id', 'title', 'overview', 'release_date', 'vote_average', 'vote_count', 'poster_path', 'genre_ids']]
    df = df.rename(columns={
        'id': 'filmId',
        'title': 'baslik',
        'overview': 'ozet',
        'release_date': 'cikisTarihi',
        'vote_average': 'ortalamaPuan',
        'vote_count': 'voteCount',
        'poster_path': 'afisPath'
    })

    cast_list = []
    director_list = []
    print("Her film için oyuncu/yönetmen detayları çekiliyor...")
    for film_id in tqdm(df['filmId'], desc="Detaylar alınıyor"):
        cast, director = get_movie_details(film_id)
        cast_list.append(cast)
        director_list.append(director)
        time.sleep(0.1)

    df['cast'] = cast_list
    df['director'] = director_list
    df['genres'] = df['genre_ids'].astype(str)
    df = df.drop(columns=['genre_ids'])

    conn = sqlite3.connect(DB_FILE)
    df.to_sql('Movies', conn, if_exists='replace', index=False)
    conn.close()
    
    print(f"\nBaşarıyla '{DB_FILE}' adında veritabanı oluşturuldu ve {len(df)} film eklendi.")


if __name__ == '__main__':
    movie_list = fetch_top_movies()
    create_database(movie_list)