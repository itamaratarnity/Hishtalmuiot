using FinalProject.Classes.Models;
using FinalProject.Classes.Models.DataObjects;
using FinalProject.Classes.Services.Common;
using System.Diagnostics;
using System.Runtime.InteropServices.ObjectiveC;

namespace FinalProject.Classes.Services.Rents
{

    public class RendFindDataService : IFind<RentDto>
    {
        #region Fields
        /// <summary>
        /// The service
        /// </summary>
        IDataService service;
        #endregion
        #region Properties
        #endregion
        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="RentsDataService"/> class.
        /// </summary>
        /// <param name="service">The service.</param>
        public RendFindDataService(IDataService service)
        {
            this.service = service;
        }

        public async Task<RentDto> Find(Predicate<RentDto> predicate)
        {
            if (predicate == null)
            {
                throw new ArgumentNullException(nameof(predicate), "Predicate cannot be null");
            }

            RentDto rentDto = await this.service.GetConnection().Table<RentDto>().FirstOrDefaultAsync(r => predicate(r));
            return rentDto ?? throw new InvalidOperationException("No matching RentDto found");
        }
        #endregion
        #region Methods
        #endregion
    }
}