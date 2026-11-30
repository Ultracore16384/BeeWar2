using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Project.Libraries.ScreenMath;
using Project.Libraries.CustomCalculations;

public class UIHolder : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private Vector2 offsetPerCard = new Vector2(5f, -5f);
    [SerializeField] private float jitterAngle = 3f; 

    [SerializeField] private float hoverAngle = 30f; 
    [SerializeField] private float hoverLerpSpeed = 12f;
    [SerializeField] private Vector2 hoverOffset = new Vector2(0f, 8f);
    [SerializeField] private int maxVisibleCards = 10;

    private readonly List<GameObject> _saved = new List<GameObject>();
    private readonly List<StackCard> _cards = new List<StackCard>();
    private bool _hovered;

    private class StackCard
    {
        public RectTransform rect;
        public Image image;
        public Vector2 restPos;
        public float restAngle;
        public Vector2 pos;
        public float angle;
    }

    public int Count => _cards.Count;
    public int Choosed => _hovered ? CustomCalculations.getOffsetIndex(ScreenMath.mouseCanvasPosF() - (Vector2)GetComponent<RectTransform>().position, offsetPerCard) : -1;

    public bool AddToStack(GameObject uiObject)
    {
        if (uiObject == null) return false;

        Image source = uiObject.GetComponent<Image>();
        if (source == null || source.sprite == null) return false;

        _saved.Add(uiObject);
        uiObject.GetComponent<RectTransform>().position = GetComponent<RectTransform>().position;
        uiObject.SetActive(false);

        GameObject go = new GameObject($"StackCard_{_cards.Count}");
        go.transform.SetParent(transform, false);
        go.layer = 5;

        RectTransform rect = go.AddComponent<RectTransform>();
        rect.sizeDelta = source.GetComponent<RectTransform>().sizeDelta;
        rect.localScale = source.GetComponent<RectTransform>().localScale;

        Image img = go.AddComponent<Image>();
        img.sprite = source.sprite;
        img.color = source.color;
        img.type = source.type;
        img.preserveAspect = source.preserveAspect;
        img.raycastTarget = false;

        _cards.Add(new StackCard { rect = rect, image = img });
        Rearrange();
        return true;
    }

    public void ClearStack()
    {
        foreach (StackCard card in _cards)
            if (card.rect != null) Destroy(card.rect.gameObject);

        _cards.Clear();
        _saved.Clear();
        Rearrange();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _hovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _hovered = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        switch (eventData.button)
        {
            case PointerEventData.InputButton.Right:
                TryPick();
                break;
            case PointerEventData.InputButton.Left:
                TryTake();
                break;
            case PointerEventData.InputButton.Middle:
                break;
        }
    }

    private void TryPick()
    {
        if (_hovered && ViewManager.Instance.TryRemove(out GameObject picked)) AddToStack(picked);
    }

    private void TryTake()
    {
        if (_cards.Count == 0 || !_hovered) return;

        int c = Choosed;
        if (c > -1 && c < Count && ViewManager.Instance.TryChoose(_saved[c])) Take(c);
    }

    private void Take(int i)
    {
        StackCard card = _cards[i];
        GameObject savedObject = _saved[i];

        _cards.RemoveAt(i);
        _saved.RemoveAt(i);
        if (card.rect != null) Destroy(card.rect.gameObject);

        Rearrange();
        RestoreObject(savedObject);
    }

    private void RestoreObject(GameObject savedObject)
    {
        if (savedObject == null) return;

        savedObject.SetActive(true);
    }

    private void Rearrange()
    {
        int count = _cards.Count;
        int firstVisible = Mathf.Max(0, count - maxVisibleCards);

        for (int i = 0; i < count; i++)
        {
            StackCard card = _cards[i];
            int depth = i - firstVisible;
            bool hidden = depth < 0;

            card.rect.SetSiblingIndex(i);

            float noise = Mathf.Sin(i * 12.9898f) * 43758.5453f;
            noise -= Mathf.Floor(noise);
            float jitter = noise * 2f - 1f;

            card.restAngle = hidden ? 0f : jitter * jitterAngle;
            card.restPos = hidden ? Vector2.zero : Vector2.Scale(offsetPerCard, new Vector2(depth, depth));
        }
    }

    private void Update()
    {
        if (_cards.Count == 0) return;

        int topIndex = _cards.Count - 1;

        for (int i = 0; i < _cards.Count; i++)
        {
            StackCard card = _cards[i];

            float targetAngle = card.restAngle;
            Vector2 targetPos = card.restPos;

            if (_hovered && i == Choosed)
            {
                targetAngle = hoverAngle;
                targetPos += hoverOffset;
                _cards[i].image.transform.SetAsLastSibling();
            }

            card.angle = Mathf.LerpAngle(card.angle, targetAngle, Time.deltaTime * hoverLerpSpeed);
            card.pos = Vector2.Lerp(card.pos, targetPos, Time.deltaTime * hoverLerpSpeed);

            card.rect.localRotation = Quaternion.Euler(0f, 0f, card.angle);
            card.rect.anchoredPosition = card.pos;
        }
    }
}