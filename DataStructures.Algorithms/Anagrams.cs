/*
 * Agent Rating System
 *
 * Background:
 * After each customer service interaction, customers are asked to rate their experience
 * with a support agent on a scale from 1 (worst) to 5 (best).
 *
 * Problem:
 * Design and implement a system to track and analyze agent ratings.
 *
 * Requirements:
 * 1. Implement a function to record a single rating for an agent
 *
 * 2. Implement a function to retrieve average ratings for all agents
 *    - Output: List of agents with their average ratings, sorted in descending order
 *    - Agents with higher average ratings should appear first
 *
 *
 */
// Agent Rating
//-Total Rating,RatingCount
//Average = TotalRating / RatingCount
// fun Record Rating
// GetAverageRatings(LINQ) Expression query 
// AgentName/Employee, Rating
// AgentId : 1, Rating : 4.5, Count : 5
// AgentId : 2, Rating : 4.7, Count : 9
// lock ThreadSafe
// Client ---> API Gateway--> Rating Agent --> Messaging System ---> Async Proess --> Business process --> DB

namespace DataStructures.Algorithms
{
    public class SiteMinder : IExecute
    {
        private readonly Dictionary<int, AgentRating> agentRatings = new();
        // HashMap in kotlin SortedBy {it.average}
        public void Execute()
        {
            Console.WriteLine("Agent Rating System");
            Console.WriteLine("1. Rate Agent");
            Console.WriteLine("2. View Average Ratings");
        }

        public async Task RateAgent(int agentId, int rating)
        {
            if (agentId < 0)
                throw new ArgumentException("Agent ID must be a non-negative integer.", nameof(agentId));

            if (rating < 1 || rating > 5)
            {
                throw new ArgumentException("Rating must be between 1 and 5.", nameof(rating));
            }

            if(agentRatings.ContainsKey(agentId))
            {
                agentRatings[agentId] = new AgentRating();
                {
                    agentRatings[agentId].TotalRatings += rating;
                    agentRatings[agentId].RatingCount++;
                }
            }
        }

        public List<(int agentId, double averageRating)> GetAverageRatings()
        {
            return new List<(int agentId, double averageRating)>();
        }

    }

    public class AgentRating
    {
        public int TotalRatings { get; set; }
        public int RatingCount { get; set; }

        public double Average => TotalRatings / RatingCount;
    }
}
