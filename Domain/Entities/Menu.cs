using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Menu : BaseEntity<int> // Use int
{
    public string Name { get; private set; }
    public string Path { get; private set; } = string.Empty;
    public string Icon { get; private set; } = string.Empty;
    public ICollection<SubMenu> SubMenus { get; set; }
    public ICollection<Permission> Permissions { get; set; }
    public ICollection<MenuRole> MenuRoles { get; set; }

    private Menu() { }
    // Constructor for creating new menus
    public Menu(string name, string path , string icon)
    {
        Name = name;
        Path = path;
        Icon = icon;
    }
    // Method for updating the menu
    public void Update(string name, string path , string icon)
    {
        Name = name;
        Path = path;
        Icon = icon;
    }

}

