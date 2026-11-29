using UnityEditor;
using UnityEngine;

public class TagSelectorAttribute : PropertyAttribute { }

public interface IInputHandler
{
    public void HandlePrevPage() { }
    public void HandleNextPage() { }
    public void HandlePrevChapter() { }
    public void HandleNextChapter() { }

    public void HandleMoveUp(float up) { }
    public void HandleMoveLeft(float left) { }
    public void HandleMoveRight(float right) { }
    public void HandleMoveDown(float down) { }

    public void HandleJump() { }
    public void HandleShow() { }
    public void HandleInteract() { }

    void HandleAltMoveUp() { }
    void HandleAltLeft() { }
    void HandleAltRight() { }
    void HandleAltDown() { }

    // public virtual void HandleInventory() {  }
    // public virtual void HandleMainMenu() {  }
    // public virtual void HandlePause() {  }
}

[CreateAssetMenu(menuName = "Game/GameState")]
public class GameState : ScriptableObject
{
    public enum TaskbarLayout { None, Inherit, Travel, City, Combat, Dungeon }
    public SceneSettings sceneSettings;
    public PlayerSettings playerSettings;
    public GameplaySettings gameplaySettings;
}
