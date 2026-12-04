using UnityEngine;

namespace TechLib
{
    /// <summary>
    /// Anything the player can look at and use with E (or the USE button on touch screens).
    /// The interface says WHAT every interactable has; each class decides HOW it works.
    /// Implemented by: BookObject, PatronNPC, DeskCounter, CatalogTerminal, ShelfSign and ShopBoard.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>The text under the crosshair. An empty string shows nothing.</summary>
        string Prompt(LibraryGame game);

        /// <summary>What happens when the player presses E.</summary>
        void Use(LibraryGame game);
    }

    /// <summary>The front desk: talk to the patron or give the book, the same as looking at the patron.</summary>
    public class DeskCounter : MonoBehaviour, IInteractable
    {
        public string Prompt(LibraryGame game) { return game.ServePrompt(); }

        public void Use(LibraryGame game) { game.TryServe(); }
    }

    /// <summary>The catalog computer on the desk.</summary>
    public class CatalogTerminal : MonoBehaviour, IInteractable
    {
        public string Prompt(LibraryGame game) { return LibraryGame.UseKey + " Search the library catalog"; }

        public void Use(LibraryGame game) { game.OpenCatalog(); }
    }

    /// <summary>A bookcase. It only shows a hint: the books on it are the real interactables.</summary>
    public class ShelfSign : MonoBehaviour, IInteractable
    {
        public Category category;

        public string Prompt(LibraryGame game)
        {
            return "<size=80%>" + category.Label() + " shelf. Look at a book to pick it up.</size>";
        }

        public void Use(LibraryGame game) { }
    }

    /// <summary>The Library Shop board behind the desk.</summary>
    public class ShopBoard : MonoBehaviour, IInteractable
    {
        public string Prompt(LibraryGame game)
        {
            return LibraryGame.UseKey + " Open the Library Shop  <size=75%>(" + SaveSystem.Data.coins + " coins)</size>";
        }

        public void Use(LibraryGame game) { game.OpenShop(); }
    }
}
