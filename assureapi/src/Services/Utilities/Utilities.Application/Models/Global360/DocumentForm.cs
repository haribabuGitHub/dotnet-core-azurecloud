using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Utilities.Application.Models.Global360
{
    public class DocumentForm
    {
        /// <summary>
        /// Gets or sets the ParentName.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string ParentName { get; set; }
        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the folder identifier.
        /// </summary>
        /// <value>
        /// The folder identifier.
        /// </value>
        public string FolderId { get; set; }

        /// <summary>
        /// Gets or sets the ps identifier.
        /// </summary>
        /// <value>
        /// The ps identifier.
        /// </value>
        public int PsId { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the type identifier.
        /// </summary>
        /// <value>
        /// The type identifier.
        /// </value>
        public string TypeId { get; set; }

        /// <summary>
        /// Gets or sets the type desc.
        /// </summary>
        /// <value>
        /// The type desc.
        /// </value>
        public string TypeDesc { get; set; }

        /// <summary>
        /// Gets or sets the class identifier.
        /// </summary>
        /// <value>
        /// The class identifier.
        /// </value>
        public string classId { get; set; }

        /// <summary>
        /// Gets or sets the class desc.
        /// </summary>
        /// <value>
        /// The class desc.
        /// </value>
        public string ClassDesc { get; set; }

        /// <summary>
        /// Gets or sets the category identifier.
        /// </summary>
        /// <value>
        /// The category identifier.
        /// </value>
        public string CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the category desc.
        /// </summary>
        /// <value>
        /// The category desc.
        /// </value>
        public string CategoryDesc { get; set; }

        /// <summary>
        /// Gets or sets the screen flag.
        /// </summary>
        /// <value>
        /// The screen flag.
        /// </value>
        public string ScreenFlag { get; set; }

        //JIRA RMA-33456 ajohari2

        public string NoteId
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the keywords.
        /// </summary>
        /// <value>
        /// The keywords.
        /// </value>
        public string Keywords { get; set; }

        /// <summary>
        /// Gets or sets the notes.
        /// </summary>
        /// <value>
        /// The notes.
        /// </value>
        public string Notes { get; set; }

        /// <summary>
        /// Gets or sets the attach table.
        /// </summary>
        /// <value>
        /// The attach table.
        /// </value>
        public string AttachTable { get; set; }

        /// <summary>
        /// Gets or sets the attach record identifier.
        /// </summary>
        /// <value>
        /// The attach record identifier.
        /// </value>
        public int AttachRecordId { get; set; }

        /// <summary>
        /// Gets or sets the document attachmentlst.
        /// </summary>
        /// <value>
        /// The document attachmentlst.
        /// </value>
        public string DocumentAttachmentlst { get; set; }

        /// <summary>
        /// Gets or sets the document identifier list.
        /// </summary>
        /// <value>
        /// The document identifier list.
        /// </value>
        public string DocumentIdentifierList { get; set; }

        /// <summary>
        /// Gets or sets the file sizelst.
        /// </summary>
        /// <value>
        /// The file sizelst.
        /// </value>
        public string FileSizelst { get; set; }
    }
}
