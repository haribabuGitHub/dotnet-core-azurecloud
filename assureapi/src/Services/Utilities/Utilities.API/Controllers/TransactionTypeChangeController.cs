namespace Utilities.API.Controllers
{
    using System;
    using System.Collections.Generic;
    using Claims.Core;
    using Claims.Core.Handlers.AccessHandler;
    using Microsoft.AspNetCore.Mvc;
    using Utilities.API.Helpers;
    using Utilities.Application.Models.TransactionTypeChange;
    using Utilities.Infrastructure;

    /// <summary>
    /// TransactionTypeChangeController.
    /// </summary>
    [Route("[controller]")]
    [ApiController]
    public class TransactionTypeChangeController : NonFdmBaseController
    {
        /// <summary>
        /// The transactionTypeChangeAdaptor Interface.
        /// </summary>
        private readonly ITransactionTypeChangeAdaptor transactionTypeChangeAdaptor;

        /// <summary>
        /// Initializes a new instance of the <see cref="TransactionTypeChangeController"/> class.
        /// </summary>
        /// <param name="transactionTypeChangeAdaptor">transactionTypeChangeAdaptor.</param>
        /// <param name="sharedServices">sharedServices.</param>
        /// <param name="commonService">commonService.</param>
        public TransactionTypeChangeController(ITransactionTypeChangeAdaptor transactionTypeChangeAdaptor, ISharedServices sharedServices, ICommonService commonService)
            : base(sharedServices, commonService)
        {
            this.transactionTypeChangeAdaptor = transactionTypeChangeAdaptor ?? throw new ArgumentNullException(nameof(transactionTypeChangeAdaptor));
        }

        /// <summary>
        /// Gets the TranasctionTypeChange.
        /// </summary>
        /// <param name="controlNo">Payment Control No.</param>
        /// <returns>List of TranasctionTypeChange.</returns>
        [HttpGet]
        [Route("{controlNo}", Name = "transactiontypechange_view")]
        [ModuleAuthorize(permissionType: "view")]
        public IActionResult GetTransTypeChange([FromRoute] string controlNo)
        {
            TransactionTypeChangeMapping objTransactionTypeChange = TransactionTypeChangeHelper.GetTransTypeChangeList(this.UserLogin, this.transactionTypeChangeAdaptor, controlNo);
            objTransactionTypeChange.Options = this.CreateAccessLinks("transactiontypechange");
            return this.Ok(objTransactionTypeChange);
        }

        /// <summary>
        /// Updates the changed data for a particular payment control number.
        /// </summary>
        /// <param name="transactionTypeChangeModel">The transactiontypechange.</param>
        /// <returns>Update fundsdormancy.</returns>
        [Route("", Name = "transactiontypechange_update")]
        [HttpPut]
        [ModuleAuthorize(permissionType: "update")]
        public IActionResult UpdateTransTypeChange([FromBody] List<TransactionTypeChangeModel> transactionTypeChangeModel)
        {
            TransactionTypeChangeModel objTransactionTypeChange = TransactionTypeChangeHelper.UpdateTransTypeChangeList(this.UserLogin, this.transactionTypeChangeAdaptor, transactionTypeChangeModel);
            return this.Ok(objTransactionTypeChange);
        }
    }
}
