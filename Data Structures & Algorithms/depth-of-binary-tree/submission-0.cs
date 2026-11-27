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
    private int maxDepth;

    public int MaxDepth(TreeNode root) {
        //題目要求從根結點走，並且沿著根結點找出最深的路徑，然後計算總節點數
        //直覺:使用一個記數變數，並再使用一個Max最大變數，來分別記錄
        maxDepth = 0;
        DFS(root, 1);

        return maxDepth;

    }

    private void DFS(TreeNode node, int depth)
    {
        if(node == null)
        {
            return;
        }

        maxDepth = Math.Max(maxDepth, depth);

        DFS(node.left, depth + 1);
        DFS(node.right, depth + 1);

        return;
    }
}
