import { Observable } from 'rxjs';
import { HttpcallService } from './httpconfiguration/httpcall.service';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class OrgTreeService {

  constructor(private uxapicall: HttpcallService) { }

  getTreeList(): Observable<any> {
    const body = {
      "bExpand": true,
      "lLevel": 0, "lNode": 0,
      "sNodCat": "", "sParent": "",
      "sTableName": "", "lRowId": 0,
      "sOrgCat": "", "sChkFilter": "0",
      "sClaimDate": "", "sPolicyDate": "",
      "sEventDate": "", "bLoadToLevel": false,
      "bLookup": true, "allowedLevel": 8, "lSelectedId": 0,
      "sSelectedLevel": ""
    }
    return this.uxapicall.post('http://localhost/riskmasterapi/org/treeview', body)
  }
}
