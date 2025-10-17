using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum ScrollerDirection
{
    Top = 0,
    Bottom = 1,
    Left = 2,
    Right = 3
}

public enum ScrollDirectionType
{
    Vertical,
    Horizontal
}

/// <summary>
/// Infinite scroller
/// </summary>
public class Scroller : MonoBehaviour, IDropHandler
{

    /// <summary>
    /// Addon count views
    /// </summary>
    const int ADDON_VIEWS_COUNT = 4;

    /// <summary>
    /// Velocity for scroll to function
    /// </summary>
    Vector2 SCROLL_VELOCITY = new Vector2(0f, 50f);

    /// <summary>
    /// Delegate for heights
    /// </summary>
    public delegate int HeightItem(int index);

    /// <summary>
    /// Event for get item height
    /// </summary>
    public event HeightItem OnHeight;

    /// <summary>
    /// Delegate for widths
    /// </summary>
    public delegate int WidthtItem(int index);

    /// <summary>
    /// Event for get item width
    /// </summary>
    public event HeightItem OnWidth;

    /// <summary>
    /// Callback on item fill
    /// </summary>
    public Action<int, GameObject> OnFill = delegate { };

    /// <summary>
    /// Callback on pull action
    /// </summary>
    public Action<ScrollerDirection> OnPull = delegate { };

    [Header("Item settings")]
    /// <summary>
    /// Item list prefab
    /// </summary>
    public GameObject Prefab = null;

    [Header("Padding")]
    /// <summary>
    /// Top padding
    /// </summary>
    public int TopPadding = 10;

    /// <summary>
    /// Bottom padding
    /// </summary>
    public int BottomPadding = 10;

    [Header("Padding")]
    /// <summary>
    /// Left padding
    /// </summary>
    public int LeftPadding = 10;

    /// <summary>
    /// Right padding
    /// </summary>
    public int RightPadding = 10;

    /// <summary>
    /// Spacing between items
    /// </summary>
    public int ItemSpacing = 10;

    [Header("Directions")]
    /// <summary>
    /// Can we pull from top
    /// </summary>
    public bool IsPullTop = true;

    /// <summary>
    /// Can we pull from bottom
    /// </summary>
    public bool IsPullBottom = true;

    [Header("Directions")]
    /// <summary>
    /// Can we pull from left
    /// </summary>
    public bool IsPullLeft = true;

    /// <summary>
    /// Can we pull from right
    /// </summary>
    public bool IsPullRight = true;

    [Header("Offsets")]
    /// <summary>
    /// Coefficient when labels should action
    /// </summary>
    public float PullValue = 1.5f;

    [Header("Other")]
    /// <summary>
    /// Container for calc width/height if anchors exists
    /// </summary>
    public RectTransform ParentContainer = null;

    /// <summary>
    /// Type of scroller
    /// </summary>
    [HideInInspector]
    //public int Type = 0;
    public ScrollDirectionType Type;

    /// <summary>
    /// Scrollrect cache
    /// </summary>
    ScrollRect _scroll = null;

    /// <summary>
    /// Container rect cache
    /// </summary>
    Rect _container = new Rect();

    /// <summary>
    /// All rects cache
    /// </summary>
    RectTransform[] _rects = null;

    /// <summary>
    /// All objects cache
    /// </summary>
    GameObject[] _views = null;

    /// <summary>
    /// State is can we pull from top
    /// </summary>
    bool _isCanLoadUp = false;

    /// <summary>
    /// State is can we pull from bottom
    /// </summary>
    bool _isCanLoadDown = false;

    /// <summary>
    /// State is can we pull from left
    /// </summary>
    bool _isCanLoadLeft = false;

    /// <summary>
    /// State is can we pull from right
    /// </summary>
    bool _isCanLoadRight = false;

    /// <summary>
    /// Previous position
    /// </summary>
    int _previousPosition = -1;

    /// <summary>
    /// List items count
    /// </summary>
    int _count = 0;

    /// <summary>
    /// Items heights cache
    /// </summary>
    Dictionary<int, int> _heights = null;

    /// <summary>
    /// Items widths cache
    /// </summary>
    Dictionary<int, int> _widths = null;

    /// <summary>
    /// Items positions cache
    /// </summary>
    Dictionary<int, float> _positions = null;

    /// <summary>
    /// Cache for scroll position
    /// </summary>
    float _previousScrollPosition = -1;

    /// <summary>
    /// Cache with item indexes
    /// </summary>
    int[] _indexes = null;

    /// <summary>
    /// Item height or width for non-different lists
    /// </summary>
    float _offsetData = 0f;

    /// <summary>
    /// Check if items has different heights/widths
    /// </summary>
    bool _isComplexList = false;

    /// <summary>
    /// Init list flag
    /// </summary>
    bool _isInited = false;

    #region Get Mothod
    /// <summary>
    /// Is list has been inited
    /// </summary>
    public bool IsInited
    {
        get
        {
            return _isInited;
        }
    }

    /// <summary>
    /// Return list views count
    /// </summary>
    public int ViewsCount
    {
        get
        {
            return (_views == null) ? 0 : _views.Length;
        }
    }

    /// <summary>
    /// Current normalized position 0..1
    /// </summary>
    public float NormalizedPosition
    {
        get
        {
            return (Type == ScrollDirectionType.Vertical) ? _scroll.verticalNormalizedPosition : _scroll.horizontalNormalizedPosition;
        }
    }

    #endregion
    /// <summary>
    /// Constructor
    /// </summary>
    void Awake()
    {
        _container = (ParentContainer != null) ? ParentContainer.rect : GetComponent<RectTransform>().rect;
        _container.width = Mathf.Abs(_container.width);
        _container.height = Mathf.Abs(_container.height);
        _scroll = GetComponent<ScrollRect>();
        _scroll.onValueChanged.AddListener(OnScrollChange);
        _heights = new Dictionary<int, int>();
        _widths = new Dictionary<int, int>();
        _positions = new Dictionary<int, float>();
    }

    public bool Init()
    {
        return true;
    }

    /// <summary>
    /// Main loop to check items positions and heights
    /// </summary>
    void Update()
    {
        if (Type == ScrollDirectionType.Vertical)
        {
            UpdateVertical();
        }
        else
        {
            UpdateHorizontal();
        }
    }

    /// <summary>
    /// Main loop for vertical
    /// </summary>
    void UpdateVertical()
    {
        if (_count == 0 || !_isInited)
        {
            return;
        }
        if (_isComplexList)
        {
            var topPosition = _scroll.content.anchoredPosition.y - ItemSpacing;
            if (topPosition <= 0f && _rects[0].anchoredPosition.y < -TopPadding)
            {
                InitData(_count);
                return;
            }
            if (topPosition < 0f)
            {
                return;
            }
            if (!_positions.ContainsKey(_previousPosition) || !_heights.ContainsKey(_previousPosition))
            {
                return;
            }
            var itemPosition = Mathf.Abs(_positions[_previousPosition]) + _heights[_previousPosition];
            var position = (topPosition > itemPosition) ? _previousPosition + 1 : _previousPosition - 1;
            if (position < 0 || _scroll.velocity.y == 0.0f)
            {
                return;
            }
            if (position > _previousPosition)
            {
                if (position - _previousPosition > 1)
                {
                    position = _previousPosition + 1;
                }
                var newPosition = position % _views.Length;
                newPosition--;
                if (newPosition < 0)
                {
                    newPosition = _views.Length - 1;
                }
                var index = position + _views.Length - 1;
                if (index < _count)
                {
                    var pos = _rects[newPosition].anchoredPosition;
                    pos.y = _positions[index];
                    _rects[newPosition].anchoredPosition = pos;
                    var size = _rects[newPosition].sizeDelta;
                    size.y = _heights[index];
                    _rects[newPosition].sizeDelta = size;
                    _views[newPosition].name = index.ToString();
                    OnFill(index, _views[newPosition]);
                }
            }
            else
            {
                if (_previousPosition - position > 1)
                {
                    position = _previousPosition - 1;
                }
                var newIndex = position % _views.Length;
                var pos = _rects[newIndex].anchoredPosition;
                pos.y = _positions[position];
                _rects[newIndex].anchoredPosition = pos;
                var size = _rects[newIndex].sizeDelta;
                size.y = _heights[position];
                _rects[newIndex].sizeDelta = size;
                _views[newIndex].name = position.ToString();
                OnFill(position, _views[newIndex]);
            }
            _previousPosition = position;
        }
        else
        {
            var topPosition = _scroll.content.anchoredPosition.y - ItemSpacing;
            var offset = Mathf.FloorToInt(topPosition / (_offsetData + ItemSpacing));
            for (var i = offset; i < offset + _views.Length; i++)
            {
                var index = i % _views.Length;
                if (i < 0 || i > _count - 1 || _rects == null || !_isInited)
                {
                    continue;
                }
                var position = _rects[index].anchoredPosition;
                var size = _rects[index].sizeDelta;
                position.y = _positions[i];
                _rects[index].anchoredPosition = position;
                if (_indexes[index] != i)
                {
                    _indexes[index] = i;
                    size.y = _heights[i];
                    _rects[index].sizeDelta = size;
                    _views[index].name = i.ToString();
                    OnFill(i, _views[index]);
                }
            }
        }
    }

    /// <summary>
    /// Main loop for horizontal
    /// </summary>
    void UpdateHorizontal()
    {
        if (_count == 0 || !_isInited)
        {
            return;
        }
        if (_isComplexList)
        {
            var _leftPosition = _scroll.content.anchoredPosition.x * -1f - ItemSpacing;
            if (_leftPosition <= 0f && _rects[0].anchoredPosition.x < -LeftPadding)
            {
                InitData(_count);
                return;
            }
            if (_leftPosition < 0f)
            {
                return;
            }
            if (!_positions.ContainsKey(_previousPosition) || !_widths.ContainsKey(_previousPosition))
            {
                return;
            }
            var itemPosition = Mathf.Abs(_positions[_previousPosition]) + _widths[_previousPosition];
            var position = (_leftPosition > itemPosition) ? _previousPosition + 1 : _previousPosition - 1;
            if (position < 0 || _scroll.velocity.x == 0.0f)
            {
                return;
            }
            if (position > _previousPosition)
            {
                if (position - _previousPosition > 1)
                {
                    position = _previousPosition + 1;
                }
                var newPosition = position % _views.Length;
                newPosition--;
                if (newPosition < 0)
                {
                    newPosition = _views.Length - 1;
                }
                var index = position + _views.Length - 1;
                if (index < _count)
                {
                    var pos = _rects[newPosition].anchoredPosition;
                    pos.x = _positions[index];
                    _rects[newPosition].anchoredPosition = pos;
                    var size = _rects[newPosition].sizeDelta;
                    size.x = _widths[index];
                    _rects[newPosition].sizeDelta = size;
                    _views[newPosition].name = index.ToString();
                    OnFill(index, _views[newPosition]);
                }
            }
            else
            {
                if (_previousPosition - position > 1)
                {
                    position = _previousPosition - 1;
                }
                var newIndex = position % _views.Length;
                var pos = _rects[newIndex].anchoredPosition;
                pos.x = _positions[position];
                _rects[newIndex].anchoredPosition = pos;
                var size = _rects[newIndex].sizeDelta;
                size.x = _widths[position];
                _rects[newIndex].sizeDelta = size;
                _views[newIndex].name = position.ToString();
                OnFill(position, _views[newIndex]);
            }
            _previousPosition = position;
        }
        else
        {
            var _leftPosition = _scroll.content.anchoredPosition.x * -1f - ItemSpacing;
            var offset = Mathf.FloorToInt(_leftPosition / (_offsetData + ItemSpacing));
            for (var i = offset; i < offset + _views.Length; i++)
            {
                var index = i % _views.Length;
                if (i < 0 || i > _count - 1 || _rects == null || !_isInited)
                {
                    continue;
                }
                var position = _rects[index].anchoredPosition;
                var size = _rects[index].sizeDelta;
                position.x = _positions[i];
                _rects[index].anchoredPosition = position;
                if (_indexes[index] != i)
                {
                    _indexes[index] = i;
                    size.x = _widths[i];
                    _rects[index].sizeDelta = size;
                    _views[index].name = i.ToString();
                    OnFill(i, _views[index]);
                }
            }
        }
    }

    /// <summary>
    /// Handler on scroller
    /// </summary>
    void OnScrollChange(Vector2 vector)
    {
        if (Type == ScrollDirectionType.Vertical)
        {
            ScrollChangeVertical();
        }
        else
        {
            ScrollChangeHorizontal();
        }
    }

    /// <summary>
    /// Handler on vertical scroll change
    /// </summary>
    void ScrollChangeVertical()
    {
        _isCanLoadUp = false;
        _isCanLoadDown = false;
        if (_views == null)
        {
            return;
        }
        var z = 0f;
        var isScrollable = _scroll.verticalNormalizedPosition != 1f && _scroll.verticalNormalizedPosition != 0f;
        var y = _scroll.content.anchoredPosition.y;
        if (isScrollable)
        {
            if (_scroll.verticalNormalizedPosition < 0f)
            {
                z = y - _previousScrollPosition;
            }
            else
            {
                _previousScrollPosition = y;
            }
        }
        else
        {
            z = y;
        }
    }

    /// <summary>
    /// Handler on horizontal scroll change
    /// </summary>
    void ScrollChangeHorizontal()
    {
        _isCanLoadLeft = false;
        _isCanLoadRight = false;
        if (_views == null)
        {
            return;
        }
        var z = 0f;
        var isScrollable = _scroll.horizontalNormalizedPosition != 1f && _scroll.horizontalNormalizedPosition != 0f;
        var x = _scroll.content.anchoredPosition.x;
        if (isScrollable)
        {
            if (_scroll.horizontalNormalizedPosition > 1f)
            {
                z = x - _previousScrollPosition;
            }
            else
            {
                _previousScrollPosition = x;
            }
        }
        else
        {
            z = x;
        }
    }

    /// <summary>
    /// Hander on scroller drop pull
    /// </summary>
    public void OnDrop(PointerEventData eventData)
    {
        if (Type == ScrollDirectionType.Vertical)
        {
            DropVertical();
        }
        else
        {
            DropHorizontal();
        }
    }

    /// <summary>
    /// Handler on scroller vertical drop
    /// </summary>
    void DropVertical()
    {
        if (_isCanLoadUp)
        {
            OnPull(ScrollerDirection.Top);
        }
        else if (_isCanLoadDown)
        {
            OnPull(ScrollerDirection.Bottom);
        }
        _isCanLoadUp = false;
        _isCanLoadDown = false;
    }

    /// <summary>
    /// Handler on scroller horizontal drop
    /// </summary>
    void DropHorizontal()
    {
        if (_isCanLoadLeft)
        {
            OnPull(ScrollerDirection.Left);
        }
        else if (_isCanLoadRight)
        {
            OnPull(ScrollerDirection.Right);
        }
        _isCanLoadLeft = false;
        _isCanLoadRight = false;
    }

    /// <summary>
    /// Init list
    /// </summary>
    /// <param name="count">Items count</param>
    /// <param name="isOtherSide">Go to bottom or right on init</param>
    public void InitData(int count, bool isOtherSide = false)
    {
        if (count <= 0)
        {
            Debug.LogWarning("Can't init empty list!");
            return;
        }
        _isInited = true;
        if (Type == ScrollDirectionType.Vertical)
        {
            InitVertical(count, isOtherSide);
        }
        else
        {
            InitHorizontal(count, isOtherSide);
        }
    }

    /// <summary>
    /// Init vertical list
    /// </summary>
    /// <param name="count">Item count</param>
    /// <param name="isOtherSide">Go to bottom on init</param>
    void InitVertical(int count, bool isOtherSide = false)
    {
        var height = CalcSizesPositions(count);
        CreateViews();
        _previousPosition = 0;
        _count = count;
        _scroll.content.sizeDelta = new Vector2(_scroll.content.sizeDelta.x, height);
        var pos = _scroll.content.anchoredPosition;
        pos.y = isOtherSide ? height : 0f;
        _scroll.content.anchoredPosition = pos;
        for (var i = 0; i < _views.Length; i++)
        {
            var showed = i < count;
            _views[i].SetActive(showed);
            if (i + 1 > _count)
            {
                continue;
            }
            var index = i;
            if (isOtherSide)
            {
                index = (count >= _views.Length) ? count - _views.Length + i : i;
            }
            pos = _rects[i].anchoredPosition;
            pos.y = _positions[index];
            pos.x = 0f;
            _rects[i].anchoredPosition = pos;
            var size = _rects[i].sizeDelta;
            size.y = _heights[index];
            _rects[i].sizeDelta = size;
            _views[i].name = i.ToString();
            OnFill(index, _views[i]);
        }
    }

    /// <summary>
    /// Init horizontal list
    /// </summary>
    /// <param name="count">Item count</param>
    /// <param name="isOtherSide">Go to right on init</param>
    void InitHorizontal(int count, bool isOtherSide = false)
    {
        var width = CalcSizesPositions(count);
        CreateViews();
        _previousPosition = 0;
        _count = count;
        _scroll.content.sizeDelta = new Vector2(width, _scroll.content.sizeDelta.y);
        var pos = _scroll.content.anchoredPosition;
        pos.x = isOtherSide ? width : 0f;
        _scroll.content.anchoredPosition = pos;
        for (var i = 0; i < _views.Length; i++)
        {
            var showed = i < count;
            _views[i].SetActive(showed);
            if (i + 1 > _count)
            {
                continue;
            }
            var index = i;
            if (isOtherSide)
            {
                index = (count >= _views.Length) ? count - _views.Length + i : i;
            }
            pos = _rects[i].anchoredPosition;
            pos.x = _positions[index];
            pos.y = 0f;
            _rects[i].anchoredPosition = pos;
            var size = _rects[i].sizeDelta;
            size.x = _widths[index];
            _rects[i].sizeDelta = size;
            _views[i].name = i.ToString();
            OnFill(index, _views[i]);
        }
    }

    /// <summary>
    /// Calc all items height and positions
    /// </summary>
    /// <returns>Common content height</returns>
    float CalcSizesPositions(int count)
    {
        return (Type == ScrollDirectionType.Vertical) ? CalcSizesPositionsVertical(count) : CalcSizesPositionsHorizontal(count);
    }

    /// <summary>
    /// Calc all items height and positions
    /// </summary>
    /// <returns>Common content height</returns>
    float CalcSizesPositionsVertical(int count)
    {
        _heights.Clear();
        _positions.Clear();
        _offsetData = 0f;
        var result = 0f;
        for (var i = 0; i < count; i++)
        {
            _heights[i] = OnHeight(i);
            _offsetData += _heights[i];
            _positions[i] = -(TopPadding + i * ItemSpacing + result);
            result += _heights[i];
        }
        _offsetData /= count;
        _isComplexList = _offsetData != _heights[0];
        result += TopPadding + BottomPadding + (count == 0 ? 0 : ((count - 1) * ItemSpacing));
        return result;
    }

    /// <summary>
    /// Calc all items width and positions
    /// </summary>
    /// <returns>Common content width</returns>
    float CalcSizesPositionsHorizontal(int count)
    {
        _widths.Clear();
        _positions.Clear();
        var result = 0f;
        for (var i = 0; i < count; i++)
        {
            _widths[i] = OnWidth(i);
            _offsetData += _widths[i];
            _positions[i] = LeftPadding + i * ItemSpacing + result;
            result += _widths[i];
        }
        _offsetData /= count;
        _isComplexList = _offsetData != _widths[0];
        result += LeftPadding + RightPadding + (count == 0 ? 0 : ((count - 1) * ItemSpacing));
        return result;
    }

    /// <summary>
    /// Update list after load new items
    /// </summary>
    /// <param name="count">Total items count</param>
    /// <param name="newCount">Added items count</param>
    /// <param name="direction">Direction to add</param>
    public void ApplyDataTo(int count, int newCount, ScrollerDirection direction)
    {
        if (!_isInited)
        {
            return;
        }
        if (Type == ScrollDirectionType.Vertical)
        {
            ApplyDataToVertical(count, newCount, direction);
        }
        else
        {
            ApplyDataToHorizontal(count, newCount, direction);
        }
    }

    /// <summary>
    /// Update list after load new items for vertical scroller
    /// </summary>
    /// <param name="count">Total items count</param>
    /// <param name="newCount">Added items count</param>
    /// <param name="direction">Direction to add</param>
    void ApplyDataToVertical(int count, int newCount, ScrollerDirection direction)
    {
        if (_count == 0 || count <= _views.Length)
        {
            InitData(count);
            return;
        }
        _count = count;
        var height = CalcSizesPositions(count);
        _scroll.content.sizeDelta = new Vector2(_scroll.content.sizeDelta.x, height);
        var pos = _scroll.content.anchoredPosition;
        if (direction == ScrollerDirection.Top)
        {
            var y = 0f;
            for (var i = 0; i < newCount; i++)
            {
                y += _heights[i] + ItemSpacing;
            }
            pos.y = y;
            _previousPosition = newCount;
        }
        _scroll.content.anchoredPosition = pos;
        var topPosition = _scroll.content.anchoredPosition.y - ItemSpacing;
        var itemPosition = Mathf.Abs(_positions[_previousPosition]) + _heights[_previousPosition];
        var position = (topPosition > itemPosition) ? _previousPosition + 1 : _previousPosition - 1;
        if (position < 0)
        {
            _previousPosition = 0;
            position = 1;
        }
        if (!_isComplexList)
        {
            for (var i = 0; i < _indexes.Length; i++)
            {
                _indexes[i] = -1;
            }
        }
        for (var i = 0; i < _views.Length; i++)
        {
            var newIndex = position % _views.Length;
            if (newIndex < 0)
            {
                continue;
            }
            _views[newIndex].SetActive(true);
            _views[newIndex].name = position.ToString();
            OnFill(position, _views[newIndex]);
            pos = _rects[newIndex].anchoredPosition;
            pos.y = _positions[position];
            _rects[newIndex].anchoredPosition = pos;
            var size = _rects[newIndex].sizeDelta;
            size.y = _heights[position];
            _rects[newIndex].sizeDelta = size;
            position++;
            if (position == _count)
            {
                break;
            }
        }
    }

    /// <summary>
    /// Update list after load new items for horizontal scroller
    /// </summary>
    /// <param name="count">Total items count</param>
    /// <param name="newCount">Added items count</param>
    /// <param name="direction">Direction to add</param>
    void ApplyDataToHorizontal(int count, int newCount, ScrollerDirection direction)
    {
        if (_count == 0 || count <= _views.Length)
        {
            InitData(count);
            return;
        }
        _count = count;
        var width = CalcSizesPositions(count);
        _scroll.content.sizeDelta = new Vector2(width, _scroll.content.sizeDelta.y);
        var pos = _scroll.content.anchoredPosition;
        if (direction == ScrollerDirection.Left)
        {
            var x = 0f;
            for (var i = 0; i < newCount; i++)
            {
                x -= _widths[i] + ItemSpacing;
            }
            pos.x = x;
            _previousPosition = newCount;
        }
        else
        {
            var w = 0f;
            for (var i = _widths.Count - 1; i >= _widths.Count - newCount; i--)
            {
                w += _widths[i] + ItemSpacing;
            }
            pos.x = -width + w + _container.width;
        }
        _scroll.content.anchoredPosition = pos;
        var _leftPosition = _scroll.content.anchoredPosition.x - ItemSpacing;
        var itemPosition = Mathf.Abs(_positions[_previousPosition]) + _widths[_previousPosition];
        var position = (_leftPosition > itemPosition) ? _previousPosition + 1 : _previousPosition - 1;
        if (position < 0)
        {
            _previousPosition = 0;
            position = 1;
        }
        if (!_isComplexList)
        {
            for (var i = 0; i < _indexes.Length; i++)
            {
                _indexes[i] = -1;
            }
        }
        for (var i = 0; i < _views.Length; i++)
        {
            var newIndex = position % _views.Length;
            if (newIndex < 0)
            {
                continue;
            }
            _views[newIndex].SetActive(true);
            _views[newIndex].name = position.ToString();
            OnFill(position, _views[newIndex]);
            pos = _rects[newIndex].anchoredPosition;
            pos.x = _positions[position];
            _rects[newIndex].anchoredPosition = pos;
            var size = _rects[newIndex].sizeDelta;
            size.x = _widths[position];
            _rects[newIndex].sizeDelta = size;
            position++;
            if (position == _count)
            {
                break;
            }
        }
    }

    /// <summary>
    /// Scroll to show item by index
    /// </summary>
    /// <param name="index">Item index</param>
    public float ScrollTo(int index)
    {
        var gap = 2;
        if (index > _count)
        {
            index = _count;
        }
        else if (index < 0)
        {
            index = 0;
        }
        if (index + _views.Length >= _count)
        {
            index = _count - _views.Length + ADDON_VIEWS_COUNT;
        }
        for (var i = 0; i < _views.Length; i++)
        {
            var position = (index < gap) ? index : index + i - gap;
            if (i + 1 > _count || position >= _count)
            {
                continue;
            }
            var pos = _rects[i].anchoredPosition;
            pos.y = _positions[position];
            _rects[i].anchoredPosition = pos;
            var size = _rects[i].sizeDelta;
            if (Type == ScrollDirectionType.Vertical)
            {
                size.y = _heights[position];
            }
            else
            {
                size.x = _widths[position];
            }
            _rects[i].sizeDelta = size;
            _views[i].SetActive(true);
            _views[i].name = position.ToString();
            OnFill(position, _views[i]);
        }
        var offset = 0f;
        for (var i = 0; i < index; i++)
        {
            if (Type == ScrollDirectionType.Vertical)
            {
                offset += _heights[i] + ItemSpacing;
            }
            else
            {
                offset -= _widths[i] + ItemSpacing;
            }
        }
        _previousPosition = index - _views.Length;
        if (_previousPosition <= 0)
        {
            InitData(_count);
        }
        var top = _scroll.content.anchoredPosition;
        if (Type == ScrollDirectionType.Vertical)
        {
            top.y = offset;
        }
        else
        {
            top.x = offset;
        }
        _scroll.content.anchoredPosition = top;
        _scroll.velocity = SCROLL_VELOCITY;


        /*float contentHeight = _scroll.content.rect.height;
        float viewportHeight = _scroll.viewport.rect.height;
        float contentY = _scroll.content.anchoredPosition.y;

        float verticalNormalizedPosition = 1f - (contentY / (contentHeight - viewportHeight));*/
        return Mathf.Clamp01(_scroll.verticalNormalizedPosition);
    }

    /// <summary>
    /// Disable all items in list
    /// </summary>
    public void RecycleAll()
    {
        _count = 0;
        if (_views == null || !_isInited)
        {
            return;
        }
        for (var i = 0; i < _views.Length; i++)
        {
            _views[i].SetActive(false);
        }
    }

    /// <summary>
    /// Disable item
    /// </summary>
    /// <param name="index">Index in list data</param>
    public void Recycle(int index)
    {
        _count--;
        var name = index.ToString();
        if (_count == 0 || !_isInited)
        {
            RecycleAll();
            return;
        }
        var height = CalcSizesPositions(_count);
        for (var i = 0; i < _views.Length; i++)
        {
            if (string.CompareOrdinal(_views[i].name, name) == 0)
            {
                _views[i].SetActive(false);
                _scroll.content.sizeDelta = new Vector2(_scroll.content.sizeDelta.x, height);
                UpdateVisible();
                UpdatePositions();
                break;
            }
        }
    }

    /// <summary>
    /// Update positions for visible items
    /// </summary>
    void UpdatePositions()
    {
        var pos = Vector2.zero;
        pos.y = 0f;
        for (var i = 0; i < _views.Length; i++)
        {
            if (i + 1 > _count)
            {
                continue;
            }
            var index = int.Parse(_views[i].name);
            if (index < _count)
            {
                pos = _rects[i].anchoredPosition;
                pos.y = _positions[i];
                pos.x = 0f;
                _rects[i].anchoredPosition = pos;
                var size = _rects[i].sizeDelta;
                if (Type == ScrollDirectionType.Vertical)
                {
                    size.y = _heights[i];
                }
                else
                {
                    size.x = _widths[i];
                }
                _rects[i].sizeDelta = size;
            }
        }
    }

    /// <summary>
    /// Update visible items with new data
    /// </summary>
    public void UpdateVisible()
    {
        if (!_isInited)
        {
            return;
        }
        for (var i = 0; i < _views.Length; i++)
        {
            var showed = i < _count;
            _views[i].SetActive(showed);
            if (i + 1 > _count)
            {
                continue;
            }
            var index = int.Parse(_views[i].name);
            if (index < _count)
            {
                OnFill(index, _views[i]);
            }
        }
    }

    /// <summary>
    /// Clear views cache
    /// Needed to recreate views after Prefab change
    /// </summary>
    /// <param name="count">Items count</param>
    public void RefreshViews(int count)
    {
        if (_views == null)
        {
            return;
        }
        _isInited = false;
        for (var i = _views.Length - 1; i >= 0; i--)
        {
            Destroy(_views[i]);
        }
        _rects = null;
        _views = null;
        _indexes = null;
        CalcSizesPositions(count);
        CreateViews(true);
    }

    /// <summary>
    /// Get all views in list
    /// </summary>
    /// <returns>Array of views</returns>
    public GameObject[] GetAllViews()
    {
        return _views;
    }

    /// <summary>
    /// Create views
    /// </summary>
    /// <param name="isForceCreate">Create views anyway</param>
    void CreateViews(bool isForceCreate = false)
    {
        if (Type == ScrollDirectionType.Vertical)
        {
            CreateViewsVertical(isForceCreate);
        }
        else
        {
            CreateViewsHorizontal(isForceCreate);
        }
    }

    /// <summary>
    /// Create view for vertical scroller
    /// </summary>
    /// <param name="isForceCreate">Create views anyway</param>
    void CreateViewsVertical(bool isForceCreate = false)
    {
        if (_views != null)
        {
            return;
        }
        var childs = _scroll.content.transform.childCount;
        if (childs > 0 && !isForceCreate)
        {
            _views = new GameObject[childs];
            for (var i = 0; i < childs; i++)
            {
                var item = _scroll.content.transform.GetChild(i);
                _views[i] = item.gameObject;
            }
        }
        else
        {
            GameObject clone;
            RectTransform rect;
            var height = 0;
            foreach (var item in _heights.Values)
            {
                height += item + ItemSpacing;
            }
            height /= _heights.Count;
            var fillCount = Mathf.RoundToInt(_container.height / height) + ADDON_VIEWS_COUNT;
            _views = new GameObject[fillCount];
            for (var i = 0; i < fillCount; i++)
            {
                clone = Instantiate(Prefab, Vector3.zero, Quaternion.identity);
                clone.transform.SetParent(_scroll.content);
                clone.transform.localScale = Vector3.one;
                clone.transform.localPosition = Vector3.zero;
                rect = clone.GetComponent<RectTransform>();
                rect.pivot = new Vector2(0.5f, 1f);
                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = Vector2.one;
                rect.offsetMax = Vector2.zero;
                rect.offsetMin = Vector2.zero;
                _views[i] = clone;
            }
        }
        _indexes = new int[_views.Length];
        _rects = new RectTransform[_views.Length];
        for (var i = 0; i < _views.Length; i++)
        {
            _rects[i] = _views[i].GetComponent<RectTransform>();
        }
    }

    /// <summary>
    /// Create view for horizontal scroller
    /// </summary>
    /// <param name="isForceCreate">Create views anyway</param>
    void CreateViewsHorizontal(bool isForceCreate = false)
    {
        if (_views != null)
        {
            return;
        }
        var childs = _scroll.content.transform.childCount;
        if (childs > 0 && !isForceCreate)
        {
            _views = new GameObject[childs];
            for (var i = 0; i < childs; i++)
            {
                var item = _scroll.content.transform.GetChild(i);
                _views[i] = item.gameObject;
            }
        }
        else
        {
            GameObject clone;
            RectTransform rect;
            var width = 0;
            foreach (var item in _widths.Values)
            {
                width += item + ItemSpacing;
            }
            width /= _widths.Count;
            var fillCount = Mathf.RoundToInt(_container.width / width) + ADDON_VIEWS_COUNT;
            _views = new GameObject[fillCount];
            for (var i = 0; i < fillCount; i++)
            {
                clone = Instantiate(Prefab, Vector3.zero, Quaternion.identity);
                clone.transform.SetParent(_scroll.content);
                clone.transform.localScale = Vector3.one;
                clone.transform.localPosition = Vector3.zero;
                rect = clone.GetComponent<RectTransform>();
                rect.pivot = new Vector2(0f, 0.5f);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = new Vector2(0f, 1f);
                rect.offsetMax = Vector2.zero;
                rect.offsetMin = Vector2.zero;
                _views[i] = clone;
            }
        }
        _indexes = new int[_views.Length];
        _rects = new RectTransform[_views.Length];
        for (var i = 0; i < _views.Length; i++)
        {
            _rects[i] = _views[i].GetComponent<RectTransform>();
        }
    }
}
