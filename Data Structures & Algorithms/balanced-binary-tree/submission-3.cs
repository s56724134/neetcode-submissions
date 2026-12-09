/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {

    public bool IsBalanced(TreeNode root) {
        //只要有一個子節點左右子樹的差超過1就回傳false
        return DfsDiffNum(root) != -1;
        
    }

    public int DfsDiffNum(TreeNode node)
    {
        // 1. Base Case：
        //    什麼情況下不需要繼續遞迴？

        // 2. Recursive Calls：
        //    我要從左、右子樹取得什麼？

        // 3. Process：
        //    取得左右結果後，現在要判斷或計算什麼？

        // 4. Return：
        //    父節點需要我回傳什麼？
        if(node == null)
        {
            return 0;
        }

        
        int leftHeight = DfsDiffNum(node.left);
        //左右子樹檢查是否平衡
        if(leftHeight == -1)
        {
            return -1;
        }

        int rightHeight = DfsDiffNum(node.right);
        
        if(rightHeight == -1)
        {
            return -1;
        }
        //檢查目前節點是否平衡
        if(Math.Abs(leftHeight - rightHeight) > 1)
        {
            return -1;
        }

        return Math.Max(leftHeight, rightHeight) + 1;
        
    }

}
