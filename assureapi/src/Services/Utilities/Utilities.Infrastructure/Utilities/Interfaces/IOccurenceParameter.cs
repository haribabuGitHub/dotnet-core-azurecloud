namespace Utilities.Infrastructure.Interfaces
{
    using Claims.Cache;
    using Utilities.Application.Models;

    public interface IOccurenceParameter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LoadEventConfiguartion"/> class.
        /// </summary>
        /// <param name="objCache">The objCache.</param>
        /// <param name="objOccurenceParameter">The objOccurenceParameter.</param>
        void LoadEventConfiguartion(LocalCache objCache, OccurenceParameter objOccurenceParameter);

        /// <summary>
        /// Initializes a new instance of the <see cref="PreSaveOccurenceParameter"/> class.
        /// </summary>
        /// <param name="objoccurenceParameter">The objoccurenceParameter.</param>
        void PreSaveOccurenceParameter(OccurenceParameter objoccurenceParameter);
    }
}
