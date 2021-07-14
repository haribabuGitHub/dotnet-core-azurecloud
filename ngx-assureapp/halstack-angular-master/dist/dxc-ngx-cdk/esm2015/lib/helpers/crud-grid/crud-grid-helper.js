import { Injectable } from '@angular/core';
import * as i0 from "@angular/core";
export class CrudGridHelper {
    constructor() {
        this.calculateTableHeight = (dataSource) => {
            let rowsCount = dataSource.length;
            let tableHeight = ((rowsCount * 48) + 57) + 'px';
            if (rowsCount > 10) {
                tableHeight = ((9 * 48) + 57) + 'px';
            }
            return tableHeight;
        };
        this.calculateFormHeight = (isExpand, tableHeight) => {
            let height = parseInt(tableHeight.substring(0, tableHeight.length - 2));
            tableHeight = (isExpand ? (height + 290) : (height - 290)) + 'px';
            return tableHeight;
        };
    }
}
CrudGridHelper.ɵprov = i0.ɵɵdefineInjectable({ factory: function CrudGridHelper_Factory() { return new CrudGridHelper(); }, token: CrudGridHelper, providedIn: "root" });
CrudGridHelper.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiY3J1ZC1ncmlkLWhlbHBlci5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvaGVscGVycy9jcnVkLWdyaWQvY3J1ZC1ncmlkLWhlbHBlci50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDOztBQUszQyxNQUFNLE9BQU8sY0FBYztJQUgzQjtRQUlJLHlCQUFvQixHQUFHLENBQUMsVUFBZSxFQUFXLEVBQUU7WUFDaEQsSUFBSSxTQUFTLEdBQUcsVUFBVSxDQUFDLE1BQU0sQ0FBQztZQUNsQyxJQUFJLFdBQVcsR0FBRyxDQUFDLENBQUMsU0FBUyxHQUFHLEVBQUUsQ0FBQyxHQUFHLEVBQUUsQ0FBQyxHQUFHLElBQUksQ0FBQztZQUNqRCxJQUFHLFNBQVMsR0FBRyxFQUFFLEVBQUM7Z0JBQ2hCLFdBQVcsR0FBRyxDQUFDLENBQUMsQ0FBQyxHQUFHLEVBQUUsQ0FBQyxHQUFHLEVBQUUsQ0FBQyxHQUFJLElBQUksQ0FBQzthQUN2QztZQUNELE9BQU8sV0FBVyxDQUFBO1FBQ3RCLENBQUMsQ0FBQTtRQUVELHdCQUFtQixHQUFHLENBQUMsUUFBaUIsRUFBRSxXQUFtQixFQUFXLEVBQUU7WUFDdEUsSUFBSSxNQUFNLEdBQUcsUUFBUSxDQUFDLFdBQVcsQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFLFdBQVcsQ0FBQyxNQUFNLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQztZQUN4RSxXQUFXLEdBQUcsQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLENBQUMsTUFBTSxHQUFHLEdBQUcsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLE1BQU0sR0FBRyxHQUFHLENBQUMsQ0FBQyxHQUFHLElBQUksQ0FBQztZQUNsRSxPQUFPLFdBQVcsQ0FBQztRQUN2QixDQUFDLENBQUE7S0FDSjs7OztZQWxCQSxVQUFVLFNBQUM7Z0JBQ1IsVUFBVSxFQUFFLE1BQU07YUFDckIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIENydWRHcmlkSGVscGVyIHtcclxuICAgIGNhbGN1bGF0ZVRhYmxlSGVpZ2h0ID0gKGRhdGFTb3VyY2U6IGFueSkgOiBzdHJpbmcgPT4ge1xyXG4gICAgICAgIGxldCByb3dzQ291bnQgPSBkYXRhU291cmNlLmxlbmd0aDtcclxuICAgICAgICBsZXQgdGFibGVIZWlnaHQgPSAoKHJvd3NDb3VudCAqIDQ4KSArIDU3KSArICdweCc7XHJcbiAgICAgICAgaWYocm93c0NvdW50ID4gMTApe1xyXG4gICAgICAgICAgdGFibGVIZWlnaHQgPSAoKDkgKiA0OCkgKyA1NykgICsgJ3B4JztcclxuICAgICAgICB9XHJcbiAgICAgICAgcmV0dXJuIHRhYmxlSGVpZ2h0XHJcbiAgICB9XHJcbiAgICBcclxuICAgIGNhbGN1bGF0ZUZvcm1IZWlnaHQgPSAoaXNFeHBhbmQ6IGJvb2xlYW4sIHRhYmxlSGVpZ2h0OiBzdHJpbmcpIDogc3RyaW5nID0+IHtcclxuICAgICAgICBsZXQgaGVpZ2h0ID0gcGFyc2VJbnQodGFibGVIZWlnaHQuc3Vic3RyaW5nKDAsIHRhYmxlSGVpZ2h0Lmxlbmd0aCAtIDIpKTtcclxuICAgICAgICB0YWJsZUhlaWdodCA9IChpc0V4cGFuZCA/IChoZWlnaHQgKyAyOTApIDogKGhlaWdodCAtIDI5MCkpICsgJ3B4JztcclxuICAgICAgICByZXR1cm4gdGFibGVIZWlnaHQ7XHJcbiAgICB9XHJcbn1cclxuIl19