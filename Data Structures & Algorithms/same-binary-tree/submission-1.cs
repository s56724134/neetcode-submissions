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
    public bool IsSameTree(TreeNode p, TreeNode q) {
        return DFS(p, q);
    }
    //走訪每一個節點，從最深部走訪只要值不一樣就回傳false
    public bool DFS(TreeNode p, TreeNode q)
    {
        if(p == null && q == null)
        {
            return true;
        }

        if(p == null || q == null)
        {
            return false;
        }

        if(p.val != q.val)
        {
            return false;
        }

        bool leftSame = DFS(p.left, q.left);
        bool rightSame = DFS(p.right, q.right);

        return leftSame && rightSame;
    }
}
