using AspCoreFirstApp.Models;
using MongoDB.Driver;

namespace AspCoreFirstApp.Services;

public class ReviewService
{
    private readonly IMongoCollection<MovieReview> _reviews;

    public ReviewService(IMongoClient client, IConfiguration configuration)
    {
        var databaseName = configuration["MongoDb:DatabaseName"]
            ?? throw new InvalidOperationException("MongoDb:DatabaseName manque.");

        _reviews = client
            .GetDatabase(databaseName)
            .GetCollection<MovieReview>("reviews");
    }

    public Task<List<MovieReview>> GetByMovieIdAsync(int movieId)
    {
        return _reviews
            .Find(review => review.MovieId == movieId)
            .ToListAsync();
    }

    public Task AddAsync(MovieReview review)
    {
        return _reviews.InsertOneAsync(review);
    }

    public double? GetAverageRating(IEnumerable<MovieReview> reviews)
    {
        return reviews.Average(review => (double?)review.Rating);
    }
}