import { Injectable } from "@angular/core";
import * as i0 from "@angular/core";
export class SortService {
    constructor() {
        //Map with all header's state
        this.mapStatesHeaders = new Map();
    }
    /** Get sorted list from given list, header's name and type of order ("asc" or "desc"). */
    getSortedList(collectionResource, columnName, order) {
        return collectionResource.sort(this.compareValues(columnName, order));
    }
    /** Compare values for sorting with given order ("asc" or "desc") and header's name. */
    compareValues(key, order) {
        return function innerSort(a, b) {
            if (!a.hasOwnProperty(key) || !b.hasOwnProperty(key)) {
                return 0;
            }
            let varA = typeof a[key] === "string" ? a[key].toUpperCase() : a[key];
            let varB = typeof b[key] === "string" ? b[key].toUpperCase() : b[key];
            let comparison = 0;
            if (varA > varB) {
                comparison = 1;
            }
            else if (varA < varB) {
                comparison = -1;
            }
            return order === "desc" ? comparison * -1 : comparison;
        };
    }
    /** Set to default state the given header id (like "header-user-user"). */
    removeOtherSortings(id) {
        let columnName = id.split("-")[1];
        let className = id.split("-")[2];
        let spanIcon = document.getElementById(`iconSort-${columnName}-${className}`);
        spanIcon.innerHTML = this.getDefaultIcon(columnName);
        this.mapStatesHeaders.set(columnName, "default");
        document.getElementById(id).setAttribute("state", "default");
    }
    /** Set default icon to the header. */
    setDefaultIconSort(el) {
        let columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getDefaultIcon(columnName);
    }
    /** Set asc icon to the header. */
    setAscIconSort(el) {
        let columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getAscIcon(columnName);
    }
    /** Set desc icon to the header. */
    setDescIconSort(el) {
        let columnName = el.elementRef.nativeElement.id;
        el.elementRef.nativeElement.children[0].innerHTML = this.getDescIcon(columnName);
    }
    /** Return default icon for the given header. */
    getDefaultIcon(columnName) {
        return `<svg id="icon_default-${columnName}" class="iconHeader" xmlns="http://www.w3.org/2000/svg" height="14" viewBox="0 0 24 24" width="24" fill="white"><path d="M0 0h24v24H0z" fill="none"/><path d="M12 5.83L15.17 9l1.41-1.41L12 3 7.41 7.59 8.83 9 12 5.83zm0 12.34L8.83 15l-1.41 1.41L12 21l4.59-4.59L15.17 15 12 18.17z"/></svg>`;
    }
    /** Return asc icon for the given header. */
    getAscIcon(columnName) {
        return `<svg id="icon_asc-${columnName}" class="iconHeader" xmlns="http://www.w3.org/2000/svg" height="14" viewBox="0 0 24 24" width="24" fill="white"><path d="M0 0h24v24H0V0z" fill="none"/><path d="M4 12l1.41 1.41L11 7.83V20h2V7.83l5.58 5.59L20 12l-8-8-8 8z"/></svg>`;
    }
    /** Return desc icon for the given header. */
    getDescIcon(columnName) {
        return `<svg id="icon_desc-${columnName}" class="iconHeader" xmlns="http://www.w3.org/2000/svg" height="14" viewBox="0 0 24 24" width="24" fill="white"><path d="M0 0h24v24H0V0z" fill="none"/><path d="M20 12l-1.41-1.41L13 16.17V4h-2v12.17l-5.58-5.59L4 12l8 8 8-8z"/></svg>`;
    }
}
SortService.ɵprov = i0.ɵɵdefineInjectable({ factory: function SortService_Factory() { return new SortService(); }, token: SortService, providedIn: "root" });
SortService.decorators = [
    { type: Injectable, args: [{
                providedIn: "root",
            },] }
];
SortService.ctorParameters = () => [];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic29ydC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtcmVzdWx0YWJsZS9zZXJ2aWNlcy9zb3J0LnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFNM0MsTUFBTSxPQUFPLFdBQVc7SUFRdEI7UUFIQSw2QkFBNkI7UUFDN0IscUJBQWdCLEdBQUcsSUFBSSxHQUFHLEVBQUUsQ0FBQztJQUVkLENBQUM7SUFFaEIsMEZBQTBGO0lBQzFGLGFBQWEsQ0FBQyxrQkFBeUIsRUFBRSxVQUFrQixFQUFFLEtBQWE7UUFDeEUsT0FBTyxrQkFBa0IsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxVQUFVLEVBQUUsS0FBSyxDQUFDLENBQUMsQ0FBQztJQUN4RSxDQUFDO0lBRUQsdUZBQXVGO0lBQy9FLGFBQWEsQ0FBQyxHQUFRLEVBQUUsS0FBYTtRQUMzQyxPQUFPLFNBQVMsU0FBUyxDQUFDLENBQUMsRUFBRSxDQUFDO1lBQzVCLElBQUksQ0FBQyxDQUFDLENBQUMsY0FBYyxDQUFDLEdBQUcsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLGNBQWMsQ0FBQyxHQUFHLENBQUMsRUFBRTtnQkFDcEQsT0FBTyxDQUFDLENBQUM7YUFDVjtZQUNELElBQUksSUFBSSxHQUFHLE9BQU8sQ0FBQyxDQUFDLEdBQUcsQ0FBQyxLQUFLLFFBQVEsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDLFdBQVcsRUFBRSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDLENBQUM7WUFDdEUsSUFBSSxJQUFJLEdBQUcsT0FBTyxDQUFDLENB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eyBJbmplY3RhYmxlIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgT3JkZXJpbmcgfSBmcm9tIFwiLi4vZGlyZWN0aXZlcy9zb3J0aW5nLmRpcmVjdGl2ZVwiO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46IFwicm9vdFwiLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgU29ydFNlcnZpY2Uge1xyXG4gIGRlZmF1bHRTb3J0OiBzdHJpbmc7XHJcbiAgYXNjU29ydDogc3RyaW5nO1xyXG4gIGRlc2NTb3J0OiBzdHJpbmc7XHJcblxyXG4gIC8vTWFwIHdpdGggYWxsIGhlYWRlcidzIHN0YXRlXHJcbiAgbWFwU3RhdGVzSGVhZGVycyA9IG5ldyBNYXAoKTtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7fVxyXG5cclxuICAvKiogR2V0IHNvcnRlZCBsaXN0IGZyb20gZ2l2ZW4gbGlzdCwgaGVhZGVyJ3MgbmFtZSBhbmQgdHlwZSBvZiBvcmRlciAoXCJhc2NcIiBvciBcImRlc2NcIikuICovXHJcbiAgZ2V0U29ydGVkTGlzdChjb2xsZWN0aW9uUmVzb3VyY2U6IGFueVtdLCBjb2x1bW5OYW1lOiBzdHJpbmcsIG9yZGVyOiBzdHJpbmcpIHtcclxuICAgIHJldHVybiBjb2xsZWN0aW9uUmVzb3VyY2Uuc29ydCh0aGlzLmNvbXBhcmVWYWx1ZXMoY29sdW1uTmFtZSwgb3JkZXIpKTtcclxuICB9XHJcblxyXG4gIC8qKiBDb21wYXJlIHZhbHVlcyBmb3Igc29ydGluZyB3aXRoIGdpdmVuIG9yZGVyIChcImFzY1wiIG9yIFwiZGVzY1wiKSBhbmQgaGVhZGVyJ3MgbmFtZS4gKi9cclxuICBwcml2YXRlIGNvbXBhcmVWYWx1ZXMoa2V5OiBhbnksIG9yZGVyOiBzdHJpbmcpIHtcclxuICAgIHJldHVybiBmdW5jdGlvbiBpbm5lclNvcnQoYSwgYikge1xyXG4gICAgICBpZiAoIWEuaGFzT3duUHJvcGVydHkoa2V5KSB8fCAhYi5oYXNPd25Qcm9wZXJ0eShrZXkpKSB7XHJcbiAgICAgICAgcmV0dXJuIDA7XHJcbiAgICAgIH1cclxuICAgICAgbGV0IHZhckEgPSB0eXBlb2YgYVtrZXldID09PSBcInN0cmluZ1wiID8gYVtrZXldLnRvVXBwZXJDYXNlKCkgOiBhW2tleV07XHJcbiAgICAgIGxldCB2YXJCID0gdHlwZW9mIGJba2V5XSA9PT0gXCJzdHJpbmdcIiA/IGJba2V5XS50b1VwcGVyQ2FzZSgpIDogYltrZXldO1xyXG4gICAgICBsZXQgY29tcGFyaXNvbiA9IDA7XHJcbiAgICAgIGlmICh2YXJBID4gdmFyQikge1xyXG4gICAgICAgIGNvbXBhcmlzb24gPSAxO1xyXG4gICAgICB9IGVsc2UgaWYgKHZhckEgPCB2YXJCKSB7XHJcbiAgICAgICAgY29tcGFyaXNvbiA9IC0xO1xyXG4gICAgICB9XHJcbiAgICAgIHJldHVybiBvcmRlciA9PT0gXCJkZXNjXCIgPyBjb21wYXJpc29uICogLTEgOiBjb21wYXJpc29uO1xyXG4gICAgfTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgdG8gZGVmYXVsdCBzdGF0ZSB0aGUgZ2l2ZW4gaGVhZGVyIGlkIChsaWtlIFwiaGVhZGVyLXVzZXItdXNlclwiKS4gKi9cclxuICByZW1vdmVPdGhlclNvcnRpbmdzKGlkOiBzdHJpbmcpIHtcclxuICAgIGxldCBjb2x1bW5OYW1lID0gaWQuc3BsaXQoXCItXCIpWzFdO1xyXG4gICAgbGV0IGNsYXNzTmFtZSA9IGlkLnNwbGl0KFwiLVwiKVsyXTtcclxuICAgIGxldCBzcGFuSWNvbiA9IGRvY3VtZW50LmdldEVsZW1lbnRCeUlkKFxyXG4gICAgICBgaWNvblNvcnQtJHtjb2x1bW5OYW1lfS0ke2NsYXNzTmFtZX1gXHJcbiAgICApO1xyXG4gICAgc3Bhbkljb24uaW5uZXJIVE1MID0gdGhpcy5nZXREZWZhdWx0SWNvbihjb2x1bW5OYW1lKTtcclxuICAgIHRoaXMubWFwU3RhdGVzSGVhZGVycy5zZXQoY29sdW1uTmFtZSwgXCJkZWZhdWx0XCIpO1xyXG4gICAgZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoaWQpLnNldEF0dHJpYnV0ZShcInN0YXRlXCIsIFwiZGVmYXVsdFwiKTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgZGVmYXVsdCBpY29uIHRvIHRoZSBoZWFkZXIuICovXHJcbiAgc2V0RGVmYXVsdEljb25Tb3J0KGVsOiBPcmRlcmluZykge1xyXG4gICAgbGV0IGNvbHVtbk5hbWUgPSBlbC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuaWQ7XHJcbiAgICBlbC5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuY2hpbGRyZW5bMF0uaW5uZXJIVE1MID0gdGhpcy5nZXREZWZhdWx0SWNvbihcclxuICAgICAgY29sdW1uTmFtZVxyXG4gICAgKTtcclxuICB9XHJcblxyXG4gIC8qKiBTZXQgYXNjIGljb24gdG8gdGhlIGhlYWRlci4gKi9cclxuICBzZXRBc2NJY29uU29ydChlbDogT3JkZXJpbmcpIHtcclxuICAgIGxldCBjb2x1bW5OYW1lID0gZWwuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LmlkO1xyXG4gICAgZWwuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LmNoaWxkcmVuWzBdLmlubmVySFRNTCA9IHRoaXMuZ2V0QXNjSWNvbihcclxuICAgICAgY29sdW1uTmFtZVxyXG4gICAgKTtcclxuICB9XHJcbiAgLyoqIFNldCBkZXNjIGljb24gdG8gdGhlIGhlYWRlci4gKi9cclxuICBzZXREZXNjSWNvblNvcnQoZWw6IE9yZGVyaW5nKSB7XHJcbiAgICBsZXQgY29sdW1uTmFtZSA9IGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5pZDtcclxuICAgIGVsLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5jaGlsZHJlblswXS5pbm5lckhUTUwgPSB0aGlzLmdldERlc2NJY29uKFxyXG4gICAgICBjb2x1bW5OYW1lXHJcbiAgICApO1xyXG4gIH1cclxuXHJcbiAgLyoqIFJldHVybiBkZWZhdWx0IGljb24gZm9yIHRoZSBnaXZlbiBoZWFkZXIuICovXHJcbiAgZ2V0RGVmYXVsdEljb24oY29sdW1uTmFtZTogc3RyaW5nKSB7XHJcbiAgICByZXR1cm4gYDxzdmcgaWQ9XCJpY29uX2RlZmF1bHQtJHtjb2x1bW5OYW1lfVwiIGNsYXNzPVwiaWNvbkhlYWRlclwiIHhtbG5zPVwiaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmdcIiBoZWlnaHQ9XCIxNFwiIHZpZXdCb3g9XCIwIDAgMjQgMjRcIiB3aWR0aD1cIjI0XCIgZmlsbD1cIndoaXRlXCI+PHBhdGggZD1cIk0wIDBoMjR2MjRIMHpcIiBmaWxsPVwibm9uZVwiLz48cGF0aCBkPVwiTTEyIDUuODNMMTUuMTcgOWwxLjQxLTEuNDFMMTIgMyA3LjQxIDcuNTkgOC44MyA5IDEyIDUuODN6bTAgMTIuMzRMOC44MyAxNWwtMS40MSAxLjQxTDEyIDIxbDQuNTktNC41OUwxNS4xNyAxNSAxMiAxOC4xN3pcIi8+PC9zdmc+YDtcclxuICB9XHJcblxyXG4gIC8qKiBSZXR1cm4gYXNjIGljb24gZm9yIHRoZSBnaXZlbiBoZWFkZXIuICovXHJcbiAgZ2V0QXNjSWNvbihjb2x1bW5OYW1lOiBzdHJpbmcpIHtcclxuICAgIHJldHVybiBgPHN2ZyBpZD1cImljb25fYXNjLSR7Y29sdW1uTmFtZX1cIiBjbGFzcz1cImljb25IZWFkZXJcIiB4bWxucz1cImh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnXCIgaGVpZ2h0PVwiMTRcIiB2aWV3Qm94PVwiMCAwIDI0IDI0XCIgd2lkdGg9XCIyNFwiIGZpbGw9XCJ3aGl0ZVwiPjxwYXRoIGQ9XCJNMCAwaDI0djI0SDBWMHpcIiBmaWxsPVwibm9uZVwiLz48cGF0aCBkPVwiTTQgMTJsMS40MSAxLjQxTDExIDcuODNWMjBoMlY3LjgzbDUuNTggNS41OUwyMCAxMmwtOC04LTggOHpcIi8+PC9zdmc+YDtcclxuICB9XHJcblxyXG4gIC8qKiBSZXR1cm4gZGVzYyBpY29uIGZvciB0aGUgZ2l2ZW4gaGVhZGVyLiAqL1xyXG4gIGdldERlc2NJY29uKGNvbHVtbk5hbWU6IHN0cmluZykge1xyXG4gICAgcmV0dXJuIGA8c3ZnIGlkPVwiaWNvbl9kZXNjLSR7Y29sdW1uTmFtZX1cIiBjbGFzcz1cImljb25IZWFkZXJcIiB4bWxucz1cImh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnXCIgaGVpZ2h0PVwiMTRcIiB2aWV3Qm94PVwiMCAwIDI0IDI0XCIgd2lkdGg9XCIyNFwiIGZpbGw9XCJ3aGl0ZVwiPjxwYXRoIGQ9XCJNMCAwaDI0djI0SDBWMHpcIiBmaWxsPVwibm9uZVwiLz48cGF0aCBkPVwiTTIwIDEybC0xLjQxLTEuNDFMMTMgMTYuMTdWNGgtMnYxMi4xN2wtNS41OC01LjU5TDQgMTJsOCA4IDgtOHpcIi8+PC9zdmc+YDtcclxuICB9XHJcbn1cclxuIl19