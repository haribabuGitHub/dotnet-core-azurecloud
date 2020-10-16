import { Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root'
})
export class CrudGridHelper {
    calculateTableHeight = (dataSource: any) : string => {
        let rowsCount = dataSource.length;
        let tableHeight = ((rowsCount + 1) * 50) + 'px';
        if(rowsCount > 10){
          tableHeight = (10 * 50)  + 'px';
        }
        return tableHeight
    }
    
    calculateFormHeight = (isExpand: boolean, tableHeight: string) : string => {
        let height = parseInt(tableHeight.substring(0, tableHeight.length - 2));
        tableHeight = (isExpand ? (height + 290) : (height - 290)) + 'px';
        return tableHeight;
    }
}
