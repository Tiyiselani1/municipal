using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MunicipalServicesApp; // Ensure access to DataStructures.cs

namespace MunicipalServicesApp
{
    public partial class ServiceRequestStatus : Form
    {
        private Dictionary<string, List<ServiceRequest>> requestsByCategory;
        private SortedDictionary<DateTime, ServiceRequest> requestsByDate;
        private HashSet<string> uniqueStatuses;
        private Stack<ServiceRequest> recentRequests;
        private Queue<ServiceRequest> pendingRequests;
        private SimplePriorityQueue<ServiceRequest> urgentRequests; // ✅ Renamed here

        public ServiceRequestStatus()
        {
            InitializeComponent(); // Designer-generated
            InitializeDataStructures();
            PopulateControls();
        }

        private void InitializeDataStructures()
        {
            requestsByCategory = new Dictionary<string, List<ServiceRequest>>();
            requestsByDate = new SortedDictionary<DateTime, ServiceRequest>();
            uniqueStatuses = new HashSet<string>();
            recentRequests = new Stack<ServiceRequest>();
            pendingRequests = new Queue<ServiceRequest>();
            urgentRequests = new SimplePriorityQueue<ServiceRequest>(
                Comparer<ServiceRequest>.Create((a, b) => b.Priority.CompareTo(a.Priority))
            ); // ✅ Renamed here

            // Sample data
            AddRequest("Pothole Repair", new DateTime(2025, 10, 14), "Roads", "Pending", 2);
            AddRequest("Water Leak", new DateTime(2025, 10, 16), "Utilities", "In Progress", 3);
            AddRequest("Trash Collection", new DateTime(2025, 10, 13), "Waste", "Completed", 1);
        }

        private void AddRequest(string title, DateTime date, string category, string status, int priority)
        {
            var request = new ServiceRequest
            {
                Title = title,
                Date = date,
                Category = category,
                Status = status,
                Priority = priority
            };

            if (!requestsByCategory.ContainsKey(category))
                requestsByCategory[category] = new List<ServiceRequest>();

            requestsByCategory[category].Add(request);
            requestsByDate[date] = request;
            uniqueStatuses.Add(status);
            pendingRequests.Enqueue(request);

            if (priority > 1)
                urgentRequests.Enqueue(request);

            recentRequests.Push(request);
        }

        private void PopulateControls()
        {
            lstRequests.Items.Clear();
            foreach (var request in requestsByDate.Values)
            {
                lstRequests.Items.Add($"{request.Title} - {request.Date:yyyy-MM-dd} ({request.Category}, {request.Status})");
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string filterTerm = txtFilter.Text.ToLower();

            var filteredRequests = requestsByCategory.Values
                .SelectMany(list => list)
                .Where(r => r.Title.ToLower().Contains(filterTerm) ||
                            r.Category.ToLower().Contains(filterTerm) ||
                            r.Status.ToLower().Contains(filterTerm))
                .ToList();

            lstRequests.Items.Clear();
            foreach (var request in filteredRequests)
            {
                lstRequests.Items.Add($"{request.Title} - {request.Date:yyyy-MM-dd} ({request.Category}, {request.Status})");
            }

            // ✅ Copy and restore queue to preview top urgent requests
            var tempList = new List<ServiceRequest>();
            var tempQueue = new SimplePriorityQueue<ServiceRequest>(urgentRequests.Comparer);

            while (urgentRequests.Count > 0)
            {
                var item = urgentRequests.Dequeue();
                tempList.Add(item);
                tempQueue.Enqueue(item);
            }

            urgentRequests = tempQueue; // Restore

            var topUrgent = tempList.OrderByDescending(r => r.Priority).Take(2).ToList();

            lblPriority.Text = "Priority Requests: " + string.Join(", ", topUrgent.Select(r => r.Title));
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            this.Hide();
        }
    }

    public class ServiceRequest
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public int Priority { get; set; }
    }

    // ✅ Custom renamed queue class
    public class SimplePriorityQueue<T>
    {
        private List<T> data;
        public IComparer<T> Comparer { get; }

        public SimplePriorityQueue(IComparer<T> comparer)
        {
            data = new List<T>();
            Comparer = comparer;
        }

        public void Enqueue(T item)
        {
            data.Add(item);
            data.Sort(Comparer);
        }

        public T Dequeue()
        {
            if (data.Count == 0) throw new InvalidOperationException("Queue is empty.");
            T item = data[0];
            data.RemoveAt(0);
            return item;
        }

        public int Count => data.Count;
    }
}
