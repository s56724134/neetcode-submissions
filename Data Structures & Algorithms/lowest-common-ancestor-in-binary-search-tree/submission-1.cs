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
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q) {
        TreeNode current = root;

        while(current != null)
        {
            //若p,q都小於current往左子樹移動
            if(p.val < current.val && q.val < current.val)
            {
                current = current.left;
            }

            //若p,q都大於current往右子樹移動
            else if(p.val > current.val && q.val > current.val)
            {
                current = current.right;
            }

            else{
                return current;
            }
        }
        return null;
    }
}
