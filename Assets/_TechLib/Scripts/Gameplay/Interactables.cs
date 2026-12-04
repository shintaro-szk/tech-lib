using UnityEngine;

namespace TechLib
{
    public interface IInteractable
    {
        string Prompt(LibraryGame game);

        void Use(LibraryGame game);
    }

    public class DeskCounter : MonoBehaviour, IInteractable
    {
        public string Prompt(LibraryGame game) { return game.ServePrompt(); }

        public void Use(LibraryGame game) { game.TryServe(); }
    }

    public class CatalogTerminal : MonoBehaviour, IInteractable
    {
        public string Prompt(LibraryGame game) { return LibraryGame.UseKey + " Search the library catalog"; }

        public void Use(LibraryGame game) { game.OpenCatalog(); }
    }

    public class ShelfSign : MonoBehaviour, IInteractable
    {
        public Category category;

        public string Prompt(LibraryGame game)
        {
            return "<size=80%>" + category.Label() + " shelf. Look at a book to pick it up.</size>";
        }

        public void Use(LibraryGame game) { }
    }

    public class ShopBoard : MonoBehaviour, IInteractable
    {
        public string Prompt(LibraryGame game)
        {
            return LibraryGame.UseKey + " Open the Library Shop  <size=75%>(" + SaveSystem.Data.coins + " coins)</size>";
        }

        public void Use(LibraryGame game) { game.OpenShop(); }
    }
}
