using System.ComponentModel;

namespace RoutesManager.Model;

public static class BindingListExtensions
{
    /// <summary>
    /// Сортирует этот BindingList<Route> по времени вылета.
    /// </summary>
    public static void SelectionSortByTakeOffTime(this BindingList<Route> routes)
    {
        int n = routes.Count;
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (routes[j].TakeOffTime < routes[minIndex].TakeOffTime)
                {
                    minIndex = j;
                }
            }

            if (minIndex != i)
            {
                (routes[minIndex], routes[i]) = (routes[i], routes[minIndex]);
            }
        }
    }
}
