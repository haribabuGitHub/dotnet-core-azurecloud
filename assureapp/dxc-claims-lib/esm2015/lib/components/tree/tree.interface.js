/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/tree/tree.interface.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
/**
 * @record
 */
export function TreeNode() { }
if (false) {
    /** @type {?} */
    TreeNode.prototype.name;
    /** @type {?} */
    TreeNode.prototype.text;
    /** @type {?} */
    TreeNode.prototype.lastName;
    /** @type {?} */
    TreeNode.prototype.ischild;
    /** @type {?} */
    TreeNode.prototype.child_name;
    /** @type {?} */
    TreeNode.prototype.code;
    /** @type {?} */
    TreeNode.prototype.id;
    /** @type {?} */
    TreeNode.prototype.level;
    /** @type {?} */
    TreeNode.prototype.abbreviation;
    /** @type {?} */
    TreeNode.prototype.children;
    /** @type {?} */
    TreeNode.prototype.icon;
    /** @type {?} */
    TreeNode.prototype.state;
}
/**
 * @record
 */
function NodeState() { }
if (false) {
    /** @type {?} */
    NodeState.prototype.opened;
    /** @type {?} */
    NodeState.prototype.disabled;
}
/**
 * @record
 */
export function CheckboxProp() { }
if (false) {
    /**
     * three_state: to avoid that fact that checking a node also check others.
     * @type {?}
     */
    CheckboxProp.prototype.three_state;
    /**
     * whole_node: to avoid checking the box just clicking the node.
     * @type {?}
     */
    CheckboxProp.prototype.whole_node;
    /**
     * tie_selection: for checking without selecting and selecting without checking.
     * @type {?}
     */
    CheckboxProp.prototype.tie_selection;
}
/** @enum {number} */
const Action = {
    SELECTED: 0,
    CHILDEXPAND: 1,
};
Action[Action.SELECTED] = 'SELECTED';
Action[Action.CHILDEXPAND] = 'CHILDEXPAND';
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidHJlZS5pbnRlcmZhY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RyZWUvdHJlZS5pbnRlcmZhY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7Ozs7QUFBQSw4QkFhQzs7O0lBWkMsd0JBQWE7O0lBQ2Isd0JBQWE7O0lBQ2IsNEJBQWlCOztJQUNqQiwyQkFBZ0I7O0lBQ2hCLDhCQUFtQjs7SUFDbkIsd0JBQWE7O0lBQ2Isc0JBQVc7O0lBQ1gseUJBQWM7O0lBQ2QsZ0NBQXFCOztJQUNyQiw0QkFBMEI7O0lBQzFCLHdCQUFhOztJQUNiLHlCQUFpQjs7Ozs7QUFHbkIsd0JBR0M7OztJQUZDLDJCQUFnQjs7SUFDaEIsNkJBQWtCOzs7OztBQUdwQixrQ0FhQzs7Ozs7O0lBVEMsbUNBQXFCOzs7OztJQUlyQixrQ0FBb0I7Ozs7O0lBSXBCLHFDQUF1Qjs7O0FBR3pCLE1BQUssTUFBTTtJQUNULFFBQVEsR0FBQTtJQUNSLFdBQVcsR0FBQTtFQUNaIiwic291cmNlc0NvbnRlbnQiOlsiZXhwb3J0IGludGVyZmFjZSBUcmVlTm9kZSB7XHJcbiAgbmFtZTogc3RyaW5nO1xyXG4gIHRleHQ6IHN0cmluZztcclxuICBsYXN0TmFtZTogc3RyaW5nO1xyXG4gIGlzY2hpbGQ6IHN0cmluZztcclxuICBjaGlsZF9uYW1lOiBzdHJpbmc7XHJcbiAgY29kZTogc3RyaW5nO1xyXG4gIGlkOiBudW1iZXI7XHJcbiAgbGV2ZWw6IHN0cmluZztcclxuICBhYmJyZXZpYXRpb246IHN0cmluZztcclxuICBjaGlsZHJlbjogQXJyYXk8VHJlZU5vZGU+O1xyXG4gIGljb246IHN0cmluZztcclxuICBzdGF0ZTogTm9kZVN0YXRlO1xyXG59XHJcblxyXG5pbnRlcmZhY2UgTm9kZVN0YXRlIHtcclxuICBvcGVuZWQ6IGJvb2xlYW47XHJcbiAgZGlzYWJsZWQ6IGJvb2xlYW47XHJcbn1cclxuXHJcbmV4cG9ydCBpbnRlcmZhY2UgQ2hlY2tib3hQcm9wIHtcclxuICAvKipcclxuICAgKiB0aHJlZV9zdGF0ZTogdG8gYXZvaWQgdGhhdCBmYWN0IHRoYXQgY2hlY2tpbmcgYSBub2RlIGFsc28gY2hlY2sgb3RoZXJzLlxyXG4gICAqL1xyXG4gIHRocmVlX3N0YXRlOiBib29sZWFuO1xyXG4gICAvKipcclxuICAgKiB3aG9sZV9ub2RlOiB0byBhdm9pZCBjaGVja2luZyB0aGUgYm94IGp1c3QgY2xpY2tpbmcgdGhlIG5vZGUuXHJcbiAgICovXHJcbiAgd2hvbGVfbm9kZTogYm9vbGVhbjtcclxuICAgLyoqXHJcbiAgICogdGllX3NlbGVjdGlvbjogZm9yIGNoZWNraW5nIHdpdGhvdXQgc2VsZWN0aW5nIGFuZCBzZWxlY3Rpbmcgd2l0aG91dCBjaGVja2luZy5cclxuICAgKi9cclxuICB0aWVfc2VsZWN0aW9uOiBib29sZWFuO1xyXG59XHJcblxyXG5lbnVtIEFjdGlvbiB7XHJcbiAgU0VMRUNURUQsXHJcbiAgQ0hJTERFWFBBTkRcclxufVxyXG5cclxuIl19