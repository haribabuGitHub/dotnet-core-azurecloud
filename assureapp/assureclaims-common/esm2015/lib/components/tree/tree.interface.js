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
/** @enum {number} */
const Action = {
    SELECTED: 0,
    CHILDEXPAND: 1,
};
Action[Action.SELECTED] = 'SELECTED';
Action[Action.CHILDEXPAND] = 'CHILDEXPAND';
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidHJlZS5pbnRlcmZhY2UuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvdHJlZS90cmVlLmludGVyZmFjZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7OztBQUFBLDhCQVlDOzs7SUFYQyx3QkFBYTs7SUFDYix3QkFBYTs7SUFDYiw0QkFBaUI7O0lBQ2pCLDJCQUFnQjs7SUFDaEIsOEJBQW1COztJQUNuQix3QkFBYTs7SUFDYixzQkFBVzs7SUFDWCx5QkFBYzs7SUFDZCw0QkFBMEI7O0lBQzFCLHdCQUFhOztJQUNiLHlCQUFpQjs7Ozs7QUFHbkIsd0JBR0M7OztJQUZDLDJCQUFnQjs7SUFDaEIsNkJBQWtCOzs7QUFHcEIsTUFBSyxNQUFNO0lBQ1QsUUFBUSxHQUFBO0lBQ1IsV0FBVyxHQUFBO0VBQ1oiLCJzb3VyY2VzQ29udGVudCI6WyJleHBvcnQgaW50ZXJmYWNlIFRyZWVOb2RlIHtcclxuICBuYW1lOiBzdHJpbmc7XHJcbiAgdGV4dDogc3RyaW5nO1xyXG4gIGxhc3ROYW1lOiBzdHJpbmc7XHJcbiAgaXNjaGlsZDogc3RyaW5nO1xyXG4gIGNoaWxkX25hbWU6IHN0cmluZztcclxuICBjb2RlOiBzdHJpbmc7XHJcbiAgaWQ6IG51bWJlcjtcclxuICBsZXZlbDogc3RyaW5nO1xyXG4gIGNoaWxkcmVuOiBBcnJheTxUcmVlTm9kZT47XHJcbiAgaWNvbjogc3RyaW5nO1xyXG4gIHN0YXRlOiBOb2RlU3RhdGU7XHJcbn1cclxuXHJcbmludGVyZmFjZSBOb2RlU3RhdGUge1xyXG4gIG9wZW5lZDogYm9vbGVhbjtcclxuICBkaXNhYmxlZDogYm9vbGVhbjtcclxufVxyXG5cclxuZW51bSBBY3Rpb24ge1xyXG4gIFNFTEVDVEVELFxyXG4gIENISUxERVhQQU5EXHJcbn1cclxuIl19