import { Injectable } from "@angular/core";
import * as i0 from "@angular/core";
export class PaginationService {
    constructor() {
        this.start = 0;
        this.end = 5;
    }
    calculatePagination(pageNumber, itemsPerPage, callback) {
        if (pageNumber === 0) {
            callback({ start: 0, end: 5 });
        }
        this.start = pageNumber * itemsPerPage - itemsPerPage;
        this.end = pageNumber * itemsPerPage;
        callback({ start: this.start, end: this.end });
    }
    getCurrentStart() {
        return this.start;
    }
    getCurrentEnd() {
        return this.end;
    }
}
PaginationService.ɵprov = i0.ɵɵdefineInjectable({ factory: function PaginationService_Factory() { return new PaginationService(); }, token: PaginationService, providedIn: "root" });
PaginationService.decorators = [
    { type: Injectable, args: [{
                providedIn: "root",
            },] }
];
PaginationService.ctorParameters = () => [];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicGFnaW5hdGlvbi5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtcmVzdWx0YWJsZS9zZXJ2aWNlcy9wYWdpbmF0aW9uLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQzs7QUFLM0MsTUFBTSxPQUFPLGlCQUFpQjtJQUs1QjtRQUpBLFVBQUssR0FBRyxDQUFDLENBQUM7UUFFVixRQUFHLEdBQUcsQ0FBQyxDQUFDO0lBRU8sQ0FBQztJQUVoQixtQkFBbUIsQ0FBQyxVQUFrQixFQUFFLFlBQW9CLEVBQUUsUUFBUTtRQUNwRSxJQUFJLFVBQVUsS0FBSyxDQUFDLEVBQUU7WUFDcEIsUUFBUSxDQUFDLEVBQUUsS0FBSyxFQUFFLENBQUMsRUFBRSxHQUFHLEVBQUUsQ0FBQyxFQUFFLENBQUMsQ0FBQztTQUNoQztRQUNELElBQUksQ0FBQyxLQUFLLEdBQUcsVUFBVSxHQUFHLFlBQVksR0FBRyxZQUFZLENBQUM7UUFDdEQsSUFBSSxDQUFDLEdBQUcsR0FBRyxVQUFVLEdBQUcsWUFBWSxDQUFDO1FBQ3JDLFFBQVEsQ0FBQyxFQUFFLEtBQUssRUFBRSxJQUFJLENBQUMsS0FBSyxFQUFFLEdBQUcsRUFBRSxJQUFJLENBQUMsR0FBRyxFQUFFLENBQUMsQ0FBQztJQUNqRCxDQUFDO0lBRUQsZUFBZTtRQUNiLE9BQU8sSUFBSSxDQUFDLEtBQUssQ0FBQztJQUNwQixDQUFDO0lBRUQsYUFBYTtRQUNYLE9BQU8sSUFBSSxDQUFDLEdBQUcsQ0FBQztJQUNsQixDQUFDOzs7O1lBekJGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46IFwicm9vdFwiLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgUGFnaW5hdGlvblNlcnZpY2Uge1xyXG4gIHN0YXJ0ID0gMDtcclxuXHJcbiAgZW5kID0gNTtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7fVxyXG5cclxuICBjYWxjdWxhdGVQYWdpbmF0aW9uKHBhZ2VOdW1iZXI6IG51bWJlciwgaXRlbXNQZXJQYWdlOiBudW1iZXIsIGNhbGxiYWNrKSB7XHJcbiAgICBpZiAocGFnZU51bWJlciA9PT0gMCkge1xyXG4gICAgICBjYWxsYmFjayh7IHN0YXJ0OiAwLCBlbmQ6IDUgfSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnN0YXJ0ID0gcGFnZU51bWJlciAqIGl0ZW1zUGVyUGFnZSAtIGl0ZW1zUGVyUGFnZTtcclxuICAgIHRoaXMuZW5kID0gcGFnZU51bWJlciAqIGl0ZW1zUGVyUGFnZTtcclxuICAgIGNhbGxiYWNrKHsgc3RhcnQ6IHRoaXMuc3RhcnQsIGVuZDogdGhpcy5lbmQgfSk7XHJcbiAgfVxyXG5cclxuICBnZXRDdXJyZW50U3RhcnQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5zdGFydDtcclxuICB9XHJcblxyXG4gIGdldEN1cnJlbnRFbmQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5lbmQ7XHJcbiAgfVxyXG59XHJcbiJdfQ==