// <copyright company="DXC" file="JobFile.cs">
// Copyright © 2020, DXC
// [Copyright]
// </copyright>
using System.Collections.Generic;

namespace Utilities.Application.Models.TaskManager
{
    /// <summary>
    /// JobFile class.
    /// </summary>
    public class JobState
    {
        public JobState()
        {
            this.GraphData = default;
            this.Title = string.Empty;
            this.Name = string.Empty;
            this.Count = default;
            this.IsVisibleInDashboard = false;
            this.Id = default;
            this.Color = string.Empty;
        }

        /// <summary>
        /// Gets or sets the Is Visible In Dashboard.
        /// </summary>
        /// <value>
        /// The Is Visible In Dashboard.
        /// </value>
        public bool IsVisibleInDashboard { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Color.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Color { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Dashboard title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string DashboardTitle { get; set; }

        /// <summary>
        /// Gets or sets the GraphData.
        /// </summary>
        /// <value>
        /// The GraphData.
        /// </value>
        public DashboardJobDatasets GraphData { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>        
        public int TodayJobCount { get; set; }

        /// <summary>
        /// Gets or set Job Id
        /// </summary>
        public int Id { get; set; }
    }

    public class DashboardJobDatasets
    {
        public DashboardJobDatasets()
        {
            this.Datasets = new List<DashboardJobData>();
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public List<DashboardJobData> Datasets { get; set; }

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        /// <value>
        /// The label.
        /// </value>
        public string[] Labels { get; set; }
    }

    public class DashboardJobData
    {
        public DashboardJobData()
        {
            this.Data = new List<int>();
            this.BackgroundColor = new List<string>();
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public List<int> Data { get; set; }

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        /// <value>
        /// The label.
        /// </value>
        public string Label { get; set; }

        public List<string> BackgroundColor { get; set; }
    }

    public class JobData
    {
        public JobData()
        {
            this.Data = new List<int>();
        }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public List<int> Data { get; set; }

        /// <summary>
        /// Gets or sets the Label.
        /// </summary>
        /// <value>
        /// The Label.
        /// </value>
        public string Label { get; set; } = string.Empty;
    }

    public class DashBoardJobData
    {
        public DashBoardJobData()
        {
            this.FilteredJobsName = new List<string>();
            this.FilteredJobsData = new DashboardJobDatasets();
        }

        /// <summary>
        /// Gets or sets the FilteredJobsData.
        /// </summary>
        /// <value>
        /// The FilteredJobsData.
        /// </value>
        public DashboardJobDatasets FilteredJobsData { get; set; }

        /// <summary>
        /// Gets or sets the FilteredJobsName.
        /// </summary>
        /// <value>
        /// The FilteredJobsLabel.
        /// </value>
        public List<string> FilteredJobsName { get; set; }
    }

}
