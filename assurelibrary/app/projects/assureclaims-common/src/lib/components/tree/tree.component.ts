import { NG_VALUE_ACCESSOR, ControlValueAccessor } from '@angular/forms';
import { IRequest } from './../../models/startup/configuration.model';
import { OrgTreeService } from '../../services/org-tree.service';
import { Component, OnInit, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { TreeNode } from './tree.interface';
declare var $: any;

@Component({
  selector: 'assureclaims-common-org-tree',
  templateUrl: './tree.component.html',
  styleUrls: ['./tree.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => TreeComponent),
    multi: true
  }]
})
export class TreeComponent implements OnInit, ControlValueAccessor {
  resultValue: TreeNode | Array<TreeNode>;


  @Input('treerequest') treeRequest: IRequest;
  @Input('topnode') topNode = new Array<TreeNode>();
  @Input('allowmultipleselection') allowMultipleSelection = false;
  @Output()
  resultChange: EventEmitter<TreeNode | Array<TreeNode>> =
    new EventEmitter<TreeNode | Array<TreeNode>>();


  @Input()
  get result() {
    return this.resultValue;
  }


  set result(val) {
    this.resultValue = val;
    this.resultChange.emit(this.resultValue);
    this.registerOnChangeFn(this.resultValue);
  }

  registerOnChangeFn = (val) => { };
  registerOnTouchFn = () => { };

  constructor(private helper: OrgTreeService) {
  }

  ngOnInit(): void {
    this.populateTree();
  }


  private populateTree(level?, type?, config?) {
    this.helper.getTreeList(this.treeRequest).subscribe((response) => {
      let topNode = this.topNode;
      topNode[0].children = response.client;
      this.treeDOM(topNode, config);
    });
  }



  treeDOM(data, config) {
    if (config && config.reload) {
      if (!$('#treecontainer').jstree(true)) {
        this.CreateTreeDOM(data);
      } else {
        $('#treecontainer').jstree(true).settings.core.data = function (obj, cb) {
          if (obj.id === '#') {
            cb.call(this, data);
            $('#treecontainer').jstree(true)._data.core.state.core.open = [];
          } else {
            this.rghChildNode.parentFuncId = obj.original.id;
            ///himaa this.this.orghChildNode.chkFilter = orghierarchyVM.sChkFilter.chk ? 1 : 0;
            this.this.orghChildNode.codeid = obj.original.code;
            this.helper.childNodeList(this.orghChildNode).then(function (childNode) {
              cb.call(this, childNode);
            });
          }
        }
        $('#treecontainer').jstree().refresh();
      }
    } else {
      this.CreateTreeDOM(data);
    }
  }

  CreateTreeDOM(data) {
    $('#treecontainer').jstree({
      core: {
        multiple: this.allowMultipleSelection,
        data: function (obj, cb) {
          if (obj.id === '#') {
            cb.call(this, data);
          } else {
            //this.orghChildNode.parentFuncId = obj.original.id;
            ////jhomaaa this.orghChildNode.chkFilter = orghierarchyVM.sChkFilter.chk ? 1 : 0;
           /// this.orghChildNode.codeid = obj.original.code;
            this.helper.childNodeList(this.orghChildNode).then(function (childNode) {
              cb.call(this, childNode);
            });
          }
        }
      },
      themes: {
        theme: 'classic',
        dots: true,
        icons: true
      },
      plugins: ['contextmenu', 'themes', 'json_data'],
      contextmenu: {
        select_node: false,
        // himmaaa  'items': reportMenu
      }

    });

    $('#treecontainer').on('changed.jstree', (e, node) => {
      // if (angular.equals(node.action, 'select_node')) {
      //   orghierarchyVM.showSelected(node.node.original, true);
      // } else {
      //   //orghierarchyVM.showSelected(node.node.original, false);
      // }
    });

    $('#treecontainer').on('click', '.jstree-disabled', (e, data) => {
      let nodeModel = new Object();
      const nodeId = e.currentTarget.id.split('_')[0];
      if (nodeId) {
        const jstreeDomModel = $('#treecontainer').jstree(true)._model.data;
        if (jstreeDomModel) {
          nodeModel = jstreeDomModel[nodeId].original;
          this.result = nodeModel as TreeNode;
        }
      }
    });



    $('#treecontainer').on('open_node.jstree', function (e, data) {
      console.log('event', e);
      console.log('event data', data);
      // orghierarchyService.getTreeDetails().then(function (response) {
      //        data.instance.create_node(data.node, [{ "id": 2, "text": "Child node 1", "children": true },{ "id": 3, "text": "Child node 2" }])
      //     // cb.call(this,
      //     //     ['Root 22', 'Root 2']);
      // })
    });
  }



  writeValue(val: any): void {
    this.resultValue = val;
  }

  registerOnChange(fn: any): void {
    this.registerOnChangeFn = fn;
  }

  registerOnTouched(fn: any): void {
    this.registerOnTouchFn = fn;
  }
}
