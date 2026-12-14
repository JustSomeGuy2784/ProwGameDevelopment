using UnityEngine;

public class CloseUpBack : Interactable
{
    public override void Interact()
    {
        if (CloseUpView.Current != null) CloseUpView.Current.Close();
    }
}
