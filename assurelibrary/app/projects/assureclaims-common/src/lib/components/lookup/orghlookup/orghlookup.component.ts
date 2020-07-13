import { IRequest } from './../../../models/startup/configuration.model';
import { TreeNode } from './../../tree/tree.interface';
import { Component, OnInit, Input } from '@angular/core';

const orghLevel = [
  {
    shortCode: 'C',
    label: 'Client',
    value: 1005
  },
  {
    shortCode: 'CO',
    label: 'Company',
    value: 1006
  },
  {
    shortCode: 'O',
    label: 'Operation',
    value: 1007
  },
  {
    shortCode: 'R',
    label: 'Region',
    value: 1008
  },
  {
    shortCode: 'D',
    label: 'Division',
    value: 1009
  },
  {
    shortCode: 'L',
    label: 'Location',
    value: 1010
  },
  {
    shortCode: 'F',
    label: 'Facility',
    value: 1011
  },
  {
    shortCode: 'DT',
    label: 'Department',
    value: 1012
  }
];


@Component({
  selector: 'assureclaims-common-orghlookup',
  templateUrl: './orghlookup.component.html',
  styleUrls: ['./orghlookup.component.scss']
})
export class OrghlookupComponent implements OnInit {
  @Input('treerequest') treeRequest: IRequest;
  @Input('topnode') topNode = new Array<TreeNode>();
  @Input('allowmultipleselection') allowMultipleSelection = false;

  orghLevel = orghLevel;

  constructor() { }

  ngOnInit() {
  }

}
