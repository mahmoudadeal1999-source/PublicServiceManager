using System.ComponentModel.DataAnnotations.Schema;

namespace PublicServiceManager.Models
{
    public class UserPermission
    {
        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        public int PermissionId { get; set; }

        [ForeignKey(nameof(PermissionId))]
        public virtual Permission? Permission { get; set; }
    }
}