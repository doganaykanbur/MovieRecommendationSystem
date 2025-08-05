# Movie Recommendation Platform

A scalable and modular web platform delivering personalized movie recommendations powered by user interaction data. The system features a microservices architecture combining a performant backend API, a robust relational database, and an AI-driven recommendation engine.

---

## Key Highlights

- **Personalized Recommendations:**  
  Utilizes a dedicated AI microservice built with Python and classical machine learning (scikit-learn) to analyze user ratings and generate tailored movie suggestions.

- **Secure User Management:**  
  Implements JWT-based authentication for safe user registration and login. Users can manage profiles and passwords securely.

- **Dynamic Movie Catalog:**  
  Aggregates comprehensive movie and TV show metadata from TMDb API, including genres, cast, directors, posters, and ratings.

- **Rich Search & Filtering:**  
  Enables filtering content by genre, release year, and popularity to help users discover movies efficiently.

- **User Ratings & History:**  
  Allows users to rate movies on a 1-10 scale with real-time database updates and provides a dedicated page to review their rating history.

- **Scalable & Extensible Architecture:**  
  Designed with future growth in mind, allowing integration with mobile apps or additional services seamlessly.

---

## Technology Stack

| Layer                 | Technology                                      | Purpose                                           |
|-----------------------|------------------------------------------------|-------------------------------------------------|
| Backend API           | ASP.NET Core (.NET 6+)                          | High-performance RESTful API for business logic |
| Database              | Oracle Database (XE or Cloud)                    | Enterprise-grade, reliable data storage          |
| Frontend              | React / Razor Pages                             | Responsive and dynamic user interface             |
| Recommendation Engine | Python (Flask/FastAPI + scikit-learn)          | Machine learning-based recommendation microservice|
| External API          | TMDb API                                        | Source for enriched movie metadata                |
| Caching               | In-memory cache (e.g., Flask-Caching)           | Improve API responsiveness and reduce latency    |

---

## Architectural Overview

The platform follows a microservices design to separate concerns and allow independent scaling:

- **API Service:** Handles user management, movie data exposure, ratings, and serves frontend requests.
- **Recommendation Service:** A Python-based ML microservice that consumes user rating data and returns personalized recommendations.
- **Database Layer:** Centralized Oracle DB storing users, movies, and ratings, designed with normalized tables and appropriate constraints.
- **External Data Integration:** TMDb API is used for enriching the local movie catalog with detailed metadata.
- **Security:** JWT tokens ensure stateless, secure user sessions.
- **Caching:** Frequently accessed data and model results are cached for performance.

---

## Database Schema (Conceptual)

- **Users:** Stores user credentials, registration date, and authentication details.
- **Movies:** Contains movie metadata like title, summary, poster URLs, release date, and TMDb IDs.
- **Ratings:** Links users to movies with their rating values and timestamps, enforcing unique user-movie rating pairs.

---

## API Endpoints (Summary)

- **Authentication:**  
  - `POST /api/auth/register` — User registration  
  - `POST /api/auth/login` — User login, JWT token issuance  

- **Movies:**  
  - `GET /api/movies` — Paginated and filtered movie list  
  - `GET /api/movies/{id}` — Movie detail retrieval  
  - `GET /api/movies/search?query=` — Search movies by keyword  

- **Ratings (Authorized):**  
  - `POST /api/ratings` — Submit or update user rating  
  - `GET /api/users/me/ratings` — Retrieve current user’s ratings  

- **Recommendations (Authorized):**  
  - `GET /api/recommendations` — Fetch personalized recommendations, powered by the AI microservice  

---

## Development Roadmap

### Phase 1: Core Functionality  
- Setup infrastructure: .NET backend, Oracle DB, TMDb data ingestion  
- Implement user authentication and profile management  
- Build basic UI for browsing and rating movies  
- Develop rating persistence and retrieval  

### Phase 2: Intelligent Recommendations & UX Enhancements  
- Develop AI microservice with Python and scikit-learn for recommendations  
- Integrate AI service with backend API  
- Enhance UI with personalized recommendations and advanced filters  
- Implement user rating history page  
- Plan additional features: social interactions, watchlists, notifications  

---

## Challenges & Considerations

- **API Rate Limiting:** Cache TMDb data locally to reduce external API calls.  
- **Cold Start Problem:** Recommend globally popular movies to new users lacking rating history.  
- **Model Maintenance:** Schedule periodic retraining of recommendation models with fresh user data to keep suggestions relevant.

---




## How to Run

1. Clone the repository.  
2. Configure environment variables securely (API keys, database credentials, etc.).  
3. Initialize and seed the Oracle database with movie and user data.  
4. Start the .NET API service.  
5. Start the Python recommendation microservice.  
6. Access the frontend application.

---


## 🔐 Environment Variables Configuration

To keep sensitive information secure and separate from your source code, this project uses a `.env` file. These values are **not included** in the repository and must be created manually before running the application.

### 📁 Step-by-Step Setup

1. **Create a `.env` file** in the root directory of the project.

2. **Copy the following environment variables into `.env`**  
   Replace the placeholder values with your actual configuration.

```env
# Base URL of the .NET API
DOTNET_API_BASE_URL=http://localhost:7228/api

# Internal secret key for authenticating with internal services
INTERNAL_API_KEY=your_internal_api_key_here

# SQLite database file for movie and rating storage
DB_FILE=movies.db

# Path to the trained machine learning model
MODEL_FILE=recommendation_model.joblib

# API key for accessing The Movie Database (TMDb)
TMDB_API_KEY=your_tmdb_api_key_here

# Number of pages to fetch from TMDb (for data ingestion)
PAGES_TO_FETCH=200

# Minimum vote count for movies to be included in recommendations
MIN_VOTE_COUNT=500