using AutoMapper;
using Backend.DTOs;
using Backend.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;

namespace Backend.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<KullaniciKayitDto, Kullanici>();

            CreateMap<YeniPuanDto, Puan>()
                .ForMember(dest => dest.Deger, opt => opt.MapFrom(src => src.Puan))
                .ForMember(dest => dest.PuanlamaTarihi, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Film, FilmDto>()
                .ForMember(dest => dest.FilmId, opt => opt.MapFrom(src => src.FilmId))
                .ForMember(dest => dest.Baslik, opt => opt.MapFrom(src => src.Baslik))
                .ForMember(dest => dest.Ozet, opt => opt.MapFrom(src => src.Ozet))
                .ForMember(dest => dest.AfisPath, opt => opt.MapFrom(src => src.AfisPath))
                .ForMember(dest => dest.CikisTarihi, opt => opt.MapFrom(src => src.CikisTarihi))
                .ForMember(dest => dest.OrtalamaPuan, opt => opt.MapFrom(src => src.OrtalamaPuan))
                .ForMember(dest => dest.VoteCount, opt => opt.MapFrom(src => src.VoteCount))
                .ForMember(dest => dest.Genres, opt => opt.MapFrom(src => src.Genres))
                .ForMember(dest => dest.Director, opt => opt.MapFrom(src => src.Director))
                .ForMember(dest => dest.Cast, opt => opt.MapFrom(src => src.Cast))
                .ForMember(dest => dest.TrailerKey, opt => opt.MapFrom(src => src.TrailerKey));

            CreateMap<Puan, RatedMovieDto>()
                .ForMember(dest => dest.filmId, opt => opt.MapFrom(src => src.FilmId))
                .ForMember(dest => dest.baslik, opt => opt.MapFrom(src => src.Film.Baslik))
                .ForMember(dest => dest.afisPath, opt => opt.MapFrom(src => src.Film.AfisPath))
                .ForMember(dest => dest.userRating, opt => opt.MapFrom(src => src.Deger));

            CreateMap<Film, TrainingMovieDto>()
                .ForMember(dest => dest.FilmId, opt => opt.MapFrom(src => src.FilmId))
                .ForMember(dest => dest.Baslik, opt => opt.MapFrom(src => src.Baslik))
                .ForMember(dest => dest.Overview, opt => opt.MapFrom(src => src.Ozet))
                .ForMember(dest => dest.OrtalamaPuan, opt => opt.MapFrom(src => src.OrtalamaPuan))
                .ForMember(dest => dest.VoteCount, opt => opt.MapFrom(src => src.VoteCount));

            CreateMap<Puan, TrainingRatingDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.KullaniciId))
                .ForMember(dest => dest.MovieId, opt => opt.MapFrom(src => src.FilmId))
                .ForMember(dest => dest.RatingValue, opt => opt.MapFrom(src => src.Deger));

            CreateMap<Watchlist, WatchlistDto>()
                .ForMember(dest => dest.FilmId, opt => opt.MapFrom(src => src.Film.FilmId))
                .ForMember(dest => dest.Baslik, opt => opt.MapFrom(src => src.Film.Baslik))
                .ForMember(dest => dest.AfisPath, opt => opt.MapFrom(src => src.Film.AfisPath))
                .ForMember(dest => dest.Genres, opt => opt.MapFrom(src => src.Film.Genres))
                .ForMember(dest => dest.userRating, opt => opt.MapFrom(src =>
                    src.Film.Puanlar.Where(p => p.KullaniciId == src.KullaniciId)
                        .Select(p => (double?)p.Deger)
                        .FirstOrDefault()));
        }
    }
}
