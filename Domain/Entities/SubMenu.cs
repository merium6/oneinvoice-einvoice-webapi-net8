using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class SubMenu : BaseEntity<int> // Use int
{
    public int MenuId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Path { get; private set; } = string.Empty;
    public string DotColor { get; private set; } =string.Empty;
    public string DotShadow { get; private set; }  = string.Empty;

    public Menu Menu { get; set; }
    public ICollection<Permission> Permissions { get; set; }

    // Constructor for creating new submenus
    public SubMenu(int menuId, string name, string path, string dotColor, string dotShadow)
    {
        MenuId = menuId;
        Name = name;
        Path = path;
        DotColor = dotColor;
        DotShadow = dotShadow;
    }

    // Method for updating the submenu
    public void Update(int menuId , string name, string path, string dotColor, string dotShadow)
    {
        MenuId = menuId;
        Name = name;
        Path = path;
        DotColor = dotColor;
        DotShadow = dotShadow;
    }
}

