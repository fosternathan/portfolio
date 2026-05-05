using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Common.Data.GenericRepository.Abstractions;

namespace Arc.Dst.CloudTims.Api.Data.Entities.Base
{
    public class EntityBase: IEntity
    {
        #region Properties

        /// <summary>
        /// Gets or sets the unique identifier of this entity.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        #endregion
    }
}
