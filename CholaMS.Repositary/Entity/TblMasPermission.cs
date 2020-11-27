using System;
using System.Collections.Generic;

namespace CholaMS.Repositary.Entity
{
    public partial class TblMasPermission
    {
        public int PermissionId { get; set; }
        public string AppId { get; set; }
        public string ItemType { get; set; }
        public int? ParentId { get; set; }
        public int? MenuId { get; set; }
        public string ItemDescription { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public string ImagePath { get; set; }
        public string Url { get; set; }
    }
}
