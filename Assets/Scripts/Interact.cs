using UnityEngine;

public enum ClickableAction
{
    Examine,
    Reveal,
    PickUp,
    UseItem,
    Finish
}

public class ClickableObject : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private ClickableAction action;

    [TextArea]
    [SerializeField] private string clickMessage =
        "There is nothing interesting here.";

    [Header("Item Settings")]
    [SerializeField] private string itemName;
    [SerializeField] private string requiredItem;
    [SerializeField] private bool consumeRequiredItem = true;

    [Header("Object Changes")]
    [SerializeField] private GameObject objectToReveal;
    [SerializeField] private GameObject objectToHide;

    [TextArea]
    [SerializeField] private string successMessage =
        "Something happened.";

    private bool completed;

    private void OnMouseDown()
    {
        if (completed)
            return;

        GameManager game = GameManager.Instance;

        if (game == null)
        {
            Debug.LogError("No GameManager exists in the scene.");
            return;
        }

        switch (action)
        {
            case ClickableAction.Examine:
                game.ShowMessage(clickMessage);
                break;

            case ClickableAction.Reveal:
                game.ShowMessage(clickMessage);

                if (objectToReveal != null)
                    objectToReveal.SetActive(true);

                completed = true;
                break;

            case ClickableAction.PickUp:
                if (string.IsNullOrWhiteSpace(itemName))
                {
                    Debug.LogError("Pickup object has no item name.");
                    return;
                }

                game.AddItem(itemName);
                game.ShowMessage(successMessage);

                if (objectToHide != null)
                    objectToHide.SetActive(false);
                else
                    gameObject.SetActive(false);

                completed = true;
                break;

            case ClickableAction.UseItem:
                if (game.SelectedItem != requiredItem)
                {
                    game.ShowMessage(
                        "That item does not seem useful here."
                    );
                    return;
                }

                if (consumeRequiredItem)
                    game.RemoveItem(requiredItem);

                if (objectToHide != null)
                    objectToHide.SetActive(false);

                if (objectToReveal != null)
                    objectToReveal.SetActive(true);

                game.ShowMessage(successMessage);
                completed = true;
                break;

            case ClickableAction.Finish:
                game.ShowMessage(successMessage);
                completed = true;
                break;
        }
    }
}
