//*****************************************************************************
//** 84. Largest Rectangle in Histogram                             leetcode **
//*****************************************************************************

int max(int a, int b)
{
    return (a > b) ? a : b;
}

int largestRectangleArea(int* heights, int heightsSize)
{
    int n = heightsSize;
    int res = 0;
    int i;

    int* left = (int*)malloc(sizeof(int) * n);
    int* right = (int*)malloc(sizeof(int) * n);
    int* stack = (int*)malloc(sizeof(int) * n);
    int top = -1;

    for (i = 0; i < n; i++)
    {
        left[i] = -1;
        right[i] = n;
    }

    for (i = 0; i < n; i++)
    {
        while (top >= 0 && heights[stack[top]] >= heights[i])
        {
            right[stack[top]] = i;
            top--;
        }

        if (top >= 0)
        {
            left[i] = stack[top];
        }

        top++;
        stack[top] = i;
    }

    for (i = 0; i < n; i++)
    {
        res = max(res, heights[i] * (right[i] - left[i] - 1));
    }

    free(left);
    free(right);
    free(stack);

    return res;
}