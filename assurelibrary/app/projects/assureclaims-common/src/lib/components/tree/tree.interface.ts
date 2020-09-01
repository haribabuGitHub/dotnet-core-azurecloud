export interface TreeNode {
  name: string;
  text: string;
  lastName: string;
  ischild: string;
  child_name: string;
  code: string;
  id: number;
  level: string;
  abbreviation: string;
  children: Array<TreeNode>;
  icon: string;
  state: NodeState;
}

interface NodeState {
  opened: boolean;
  disabled: boolean;
}

enum Action {
  SELECTED,
  CHILDEXPAND
}
