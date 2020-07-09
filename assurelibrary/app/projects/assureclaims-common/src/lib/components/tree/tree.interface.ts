export interface TreeNode {
  name: string;
  text: string;
  lastname: string;
  ischild: string;
  child_name: string;
  code: string;
  id: number;
  level: string;
  children: Array<TreeNode>;
  icon: string;
  state: NodeState;
}

interface NodeState {
  opened: boolean;
  disabled: boolean;
}


