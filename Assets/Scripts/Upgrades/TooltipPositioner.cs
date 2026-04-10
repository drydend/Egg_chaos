using UnityEngine;

public static class TooltipPositioner {
    public enum SpawnSide {
        Top,
        Bottom,
        Left,
        Right
    }
    
    public static Vector2 GetTooltipPosition(RectTransform target, RectTransform tooltip, RectTransform canvas, float padding, out SpawnSide side) {
        Vector3[] targetCorners = new Vector3[4];
        target.GetWorldCorners(targetCorners);
        
        Vector3[] canvasCorners = new Vector3[4];
        canvas.GetWorldCorners(canvasCorners);
        
        Vector2 tooltipSize = tooltip.rect.size;
        
        float left = canvasCorners[0].x;
        float right = canvasCorners[2].x;
        float bottom = canvasCorners[0].y;
        float top = canvasCorners[2].y;
        
        // Центр цели
        Vector2 targetCenter = (targetCorners[0] + targetCorners[2]) * 0.5f;
        
        // Кандидаты
        Vector2 posTop = new Vector2(targetCenter.x, targetCorners[2].y + tooltipSize.y / 2 + padding);
        
        Vector2 posBottom = new Vector2(targetCenter.x, targetCorners[0].y - tooltipSize.y / 2 - padding);
        
        Vector2 posRight = new Vector2(targetCorners[2].x + tooltipSize.x / 2 + padding, targetCenter.y);
        
        Vector2 posLeft = new Vector2(targetCorners[0].x - tooltipSize.x / 2 - padding, targetCenter.y);
        
        // Проверка влезает ли
        bool Fits(Vector2 pos) {
            return pos.x - tooltipSize.x / 2 >= left && pos.x + tooltipSize.x / 2 <= right && pos.y - tooltipSize.y / 2 >= bottom && pos.y + tooltipSize.y / 2 <= top;
        }
        
        // Приоритет: сверху
        if (Fits(posTop)) {
            side = SpawnSide.Top;
            return posTop;
        }
        
        if (Fits(posBottom)) {
            side = SpawnSide.Bottom;
            return posBottom;
        }
        
        if (Fits(posRight)) {
            side = SpawnSide.Right;
            return posRight;
        }
        
        if (Fits(posLeft)) {
            side = SpawnSide.Left;
            return posLeft;
        }
        
        // fallback — просто clamp в канвас
        side = SpawnSide.Top;
        return ClampToCanvas(posTop, tooltipSize, left, right, bottom, top);
    }
    
    private static Vector2 ClampToCanvas(Vector2 pos, Vector2 size, float left, float right, float bottom, float top) {
        pos.x = Mathf.Clamp(pos.x, left + size.x / 2, right - size.x / 2);
        pos.y = Mathf.Clamp(pos.y, bottom + size.y / 2, top - size.y / 2);
        return pos;
    }
}