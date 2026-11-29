using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

public enum ActionName { move, moveCamera, zoomIn, zoomOut, jump, inventory, mainMenu, actionMenu, show, skip, selectEnemy, selectMainCategory, selectSubCatecory,
                    execute, exit, delete, purchase, selectMainAction, selectSubAction, pause, cursor }

public class MenuManager : MonoBehaviour
{
    public Sprite move;
    public Sprite moveCamera;
    public Sprite zoomIn;
    public Sprite zoomOut;
    public Sprite jump;
    public Sprite inventory;
    public Sprite mainMenu;
    public Sprite actionMenu;
    public Sprite show;
    public Sprite skip;
    public Sprite selectEnemy;
    public Sprite selectMainCategory;
    public Sprite selectSubCategory;
    public Sprite execute;
    public Sprite exit;
    public Sprite delete;
    public Sprite purchase;
    public Sprite selectMainAction;
    public Sprite selectSubAction;
    public Sprite pause;
    public Sprite cursor
    ;

    public enum ScreenRegion
    {
        TopLeft,
        Top,
        TopRight,
        Right,
        Center,
        Left,
        BottomLeft,
        Bottom,
        BottomRight,
        Fullscreen,
        AbovePlayer
    }

    public static MenuManager Instance { get; private set; }
    private bool isMenuOpen = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void PlaceMenuInRegion(GameObject menuPrefab, ScreenRegion region, int sortingOrder)
    {
        GameObject menuInstance = Instantiate(menuPrefab, transform);
        Canvas canvas = menuInstance.GetComponent<Canvas>();
        
        if (canvas != null)
        {
            canvas.sortingOrder = sortingOrder;
        }

        RectTransform menuTransform = menuInstance.GetComponent<RectTransform>();
        Vector2 menuPosition = CalculateMenuPosition(region);
        menuTransform.anchoredPosition = menuPosition;

        menuInstance.SetActive(true);

        UIElementLifecycle uiElementLifecycle = menuInstance.GetComponent<UIElementLifecycle>();
        if (uiElementLifecycle != null)
        {
            uiElementLifecycle.OnDestroyEvent += HandleUIElementDestroyed;
        }
    }

    private void HandleUIElementDestroyed(GameObject uiElement)
    {
       // EventManager.NotifyUIElementDestroyed(uiElement);
    }
    private Vector2 CalculateMenuPosition(ScreenRegion region)
    {
        return Vector2.zero;
    }

    public Sprite GetSprite(ActionName hintname)
    {
        switch (hintname)
        {
            case ActionName.actionMenu:
                return actionMenu;
            case ActionName.cursor:
                return cursor;
            case ActionName.delete:
                return delete;
            case ActionName.execute:
                return execute;
            case ActionName.exit:
                return exit;
            case ActionName.inventory:
                return inventory;
            case ActionName.jump:
                return jump;
            case ActionName.mainMenu:
                return mainMenu;
            case ActionName.move:
                return move;
            case ActionName.moveCamera:
                return moveCamera;
            case ActionName.pause:
                return pause;
            case ActionName.purchase:
                return purchase;
            case ActionName.selectEnemy:
                return selectEnemy;
            case ActionName.selectMainAction:
                return selectMainAction;
            case ActionName.selectMainCategory:
                return selectMainCategory;
            case ActionName.selectSubAction:
                return selectSubAction;
            case ActionName.selectSubCatecory:
                return selectSubCategory;
            case ActionName.show:
                return show;
            case ActionName.skip:
                return skip; 
            case ActionName.zoomIn:
                return zoomIn;
            case ActionName.zoomOut:
                return zoomOut;
        }
        return null;
    }
}

public class UIElementLifecycle : MonoBehaviour
{
    public event Action<GameObject> OnDestroyEvent;

    private void OnDestroy()
    {
        OnDestroyEvent?.Invoke(gameObject);
    }
}