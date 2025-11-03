using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    public partial class LocalEventsAndAnnouncements : Form
    {
        private Dictionary<string, List<Event>> eventsByCategory;    // Maps event categories to lists of events
        private SortedDictionary<DateTime, Event> eventsByDate;      // Stores events sorted by date
        private HashSet<string> uniqueCategories;                    // Tracks unique event categories
        private Stack<Event> recentEvents;                          // Holds recent events (LIFO)
        private Queue<Event> upcomingEvents;                        // Manages upcoming events (FIFO)
        private PriorityQueue<Event> priorityAnnouncements;         // Stores high-priority announcements

        public LocalEventsAndAnnouncements()
        {
            InitializeComponent(); // Initialize the form's UI components via the designer
            InitializeDataStructures(); // Set up initial data structures with sample data
            PopulateControls(); // Display initial event list in the UI
        }

        private void InitializeDataStructures()
        {
            // Initialize all data structures for managing events
            eventsByCategory = new Dictionary<string, List<Event>>();
            eventsByDate = new SortedDictionary<DateTime, Event>();
            uniqueCategories = new HashSet<string>();
            recentEvents = new Stack<Event>();
            upcomingEvents = new Queue<Event>();
            priorityAnnouncements = new PriorityQueue<Event>(Comparer<Event>.Create((a, b) => b.Priority.CompareTo(a.Priority))); // Sort by descending priority

            // Add sample event data
            AddEvent("Community Fair", new DateTime(2025, 10, 15), "Community", 2);
            AddEvent("Road Maintenance", new DateTime(2025, 10, 20), "Roads", 1);
            AddEvent("Water Outage", new DateTime(2025, 10, 18), "Utilities", 3);
        }

        private void AddEvent(string title, DateTime date, string category, int priority)
        {
            // Create a new event object and populate its properties
            var eventItem = new Event { Title = title, Date = date, Category = category, Priority = priority };
            // Add to category-based dictionary if category doesn't exist
            if (!eventsByCategory.ContainsKey(category))
                eventsByCategory[category] = new List<Event>();
            eventsByCategory[category].Add(eventItem);
            // Add to date-sorted dictionary (overwrites if date conflicts)
            eventsByDate[date] = eventItem;
            // Track unique categories
            uniqueCategories.Add(category);
            // Enqueue as an upcoming event
            upcomingEvents.Enqueue(eventItem);
            // Add to priority announcements if priority > 1
            if (priority > 1) priorityAnnouncements.Enqueue(eventItem);
            // Push to recent events stack
            recentEvents.Push(eventItem);
        }

        private void PopulateControls()
        {
            // Clear existing items and populate the list box with events sorted by date
            lstEvents.Items.Clear();
            foreach (var eventItem in eventsByDate.Values)
            {
                lstEvents.Items.Add($"{eventItem.Title} - {eventItem.Date:yyyy-MM-dd} ({eventItem.Category})");
            }
        }

        private void btnSearch_Click(object sender, EventArgs eventArgs) // Renamed 'e' to 'eventArgs' for clarity
        {
            // Convert search term to lowercase for case-insensitive matching
            string searchTerm = txtSearch.Text.ToLower();
            // Filter events by title or category containing the search term
            var matchingEvents = eventsByCategory.Values
                .SelectMany(list => list)
                .Where(item => item.Title.ToLower().Contains(searchTerm) || item.Category.ToLower().Contains(searchTerm)) // Renamed 'e' to 'item'
                .ToList();
            // Update list box with filtered results
            lstEvents.Items.Clear();
            foreach (var eventItem in matchingEvents)
            {
                lstEvents.Items.Add($"{eventItem.Title} - {eventItem.Date:yyyy-MM-dd} ({eventItem.Category})");
            }
            // Update recommendations based on search results
            if (matchingEvents.Any())
            {
                var recommended = RecommendEvents(matchingEvents.First().Category); // Get recommendations for the first matching category
                lblRecommendations.Text = "Recommended Events: " + string.Join(", ", recommended.Select(r => r.Title));
            }
            else
            {
                lblRecommendations.Text = "Recommended Events: No suggestions"; // Display message if no matches
            }
        }

        private List<Event> RecommendEvents(string category)
        {
            // Attempt to get events for the given category and return two random recommendations
            if (eventsByCategory.TryGetValue(category, out var categoryEvents))
            {
                return categoryEvents.OrderBy(e => Guid.NewGuid()).Take(2).ToList(); // Randomize and limit to 2
            }
            return new List<Event>(); // Return empty list if category not found
        }

        private void btnBack_Click(object sender, EventArgs eventArgs) // Renamed 'e' to 'eventArgs' for clarity
        {
            // Create and show a new MainMenu form, then hide the current LocalEventsAndAnnouncements form
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            this.Hide();
        }
    }

    public class Event
    {
        public string Title { get; set; }    // Event title
        public DateTime Date { get; set; }   // Event date
        public string Category { get; set; } // Event category
        public int Priority { get; set; }    // Event priority level
    }

    public class PriorityQueue<T>
    {
        private List<T> heap;               // Internal list to store heap elements
        private IComparer<T> comparer;      // Comparer for sorting elements

        public PriorityQueue(IComparer<T> comparer)
        {
            this.heap = new List<T>();       // Initialize empty heap
            this.comparer = comparer;        // Set the comparer for priority sorting
        }

        public void Enqueue(T item)
        {
            // Add item to the heap and perform up-heap bubbling
            heap.Add(item);
            int childIndex = heap.Count - 1;
            while (childIndex > 0)
            {
                int parentIndex = (childIndex - 1) / 2;
                if (comparer.Compare(heap[childIndex], heap[parentIndex]) >= 0) break; // Stop if in correct order
                T temp = heap[childIndex];
                heap[childIndex] = heap[parentIndex];
                heap[parentIndex] = temp;
                childIndex = parentIndex;
            }
        }

        public T Dequeue()
        {
            // Remove and return the highest priority item, then re-heapify
            if (heap.Count == 0) throw new InvalidOperationException(); // Throw exception if queue is empty
            T result = heap[0];
            int lastIndex = heap.Count - 1;
            heap[0] = heap[lastIndex];
            heap.RemoveAt(lastIndex);
            int index = 0;
            while (true)
            {
                int leftChild = 2 * index + 1;
                int rightChild = 2 * index + 2;
                int smallest = index;
                if (leftChild < heap.Count && comparer.Compare(heap[leftChild], heap[smallest]) < 0)
                    smallest = leftChild; // Update smallest if left child has higher priority
                if (rightChild < heap.Count && comparer.Compare(heap[rightChild], heap[smallest]) < 0)
                    smallest = rightChild; // Update smallest if right child has higher priority
                if (smallest == index) break; // Exit if heap property is restored
                T temp = heap[index];
                heap[index] = heap[smallest];
                heap[smallest] = temp;
                index = smallest;
            }
            return result;
        }

        internal object Take(int v)
        {
            // Note: This method is not implemented as intended; consider removing or implementing
            throw new NotImplementedException();
        }
    }
}