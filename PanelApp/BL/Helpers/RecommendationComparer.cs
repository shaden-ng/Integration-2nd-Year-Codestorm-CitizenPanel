using PanelApp.BL.Domain.meeting;

namespace PanelApp.BL.Helpers
{
    public class RecommendationComparer : IEqualityComparer<Recommendation>
    {
        public bool Equals(Recommendation x, Recommendation y)
        {
            if (x is null || y is null)
                return false;

            return x.Id == y.Id;
        }

        public int GetHashCode(Recommendation obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}