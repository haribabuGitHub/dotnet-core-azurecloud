import { OrgTreeService } from './../../services/org-tree.service';
import { Component, OnInit } from '@angular/core';

declare var $: any;

@Component({
  selector: 'assureclaims-common-org-tree',
  templateUrl: './org-tree.component.html',
  styleUrls: ['./org-tree.component.scss']
})
export class OrgTreeComponent implements OnInit {
  orghChildNode = {
    'parentFuncId': '270906',
    'codeid': 'R',
    'chkFilter': '0',
    'tablename': '',
    'RowId': '0',
    'ClaimDate': '',
    'EventDate': '',
    'PolicyDate': '',
    'RetVal': '',
    'childnodecounter': '',
    'bLookup': false,
    'allowedLevel': -1
  };
  constructor(private helper: OrgTreeService) { }

  ngOnInit(): void {
    $(function () {
      debugger;
      // 6 create an instance when the DOM is ready
      $('#jstree').jstree();
      // 7 bind to events triggered on the tree
      $('#jstree').on("changed.jstree", function (e, data) {
        console.log(data.selected);
      });
      // 8 interact with the tree - either way is OK
      $('button').on('click', function () {
        $('#jstree').jstree(true).select_node('child_node_1');
        $('#jstree').jstree('select_node', 'child_node_1');
        $.jstree.reference('#jstree').select_node('child_node_1');
      });
    });

    this.populateTree();
  }


  private populateTree(level?, type?, config?) {
    this.helper.getTreeList().subscribe((response) => {
      let topNode = [{
        'name': 'Organization Hierarchy',
        'text': 'Organization Hierarchy',
        'lastname': '3102016_PT21',
        'ischild': '1',
        'child_name': 'company',
        'code': 'C',
        'id': '20000',
        'level': '1',
        'children': [],
        'icon': "material-icons mdi mdi-file-tree icontree",
        'state': { opened: true, disabled: true }
      }];
      topNode[0].children = response.client;
      this.treeDOM(topNode, config);
    })
  }



  treeDOM(data, config) {
    if (config && config.reload) {
      if (!$('#treecontainer').jstree(true)) {
        this.CreateTreeDOM(data);
      } else {
        $('#treecontainer').jstree(true).settings.core.data = function (obj, cb) {
          if (obj.id == '#') {
            cb.call(this, data)
            $('#treecontainer').jstree(true)._data.core.state.core.open = [];
          } else {
            this.rghChildNode.parentFuncId = obj.original.id;
           ///himaa this.this.orghChildNode.chkFilter = orghierarchyVM.sChkFilter.chk ? 1 : 0;
            this.this.orghChildNode.codeid = obj.original.code;
            this.helper.childNodeList(this.orghChildNode).then(function (childNode) {
              cb.call(this, childNode);
            })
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
      'core': {
        // "check_callback": function (operation, node, parent, position, more) {
        //     return true
        // },
        'multiple': true, ///himaorghierarchyVM.multipleselectflag,
        'data': function (obj, cb) {
          if (obj.id == '#') {
            cb.call(this, data)
          } else {
            this.orghChildNode.parentFuncId = obj.original.id;
           ////jhomaaa this.orghChildNode.chkFilter = orghierarchyVM.sChkFilter.chk ? 1 : 0;
            this.orghChildNode.codeid = obj.original.code;
            this.helper.childNodeList(this.orghChildNode).then(function (childNode) {
              cb.call(this, childNode);
            })
          }
        }
      },
      "themes": {
        "theme": "classic",
        "dots": true,
        "icons": true
      },
      "plugins": ["contextmenu", "themes", "json_data"],
      'contextmenu': {
        'select_node': false,
     // himmaaa  'items': reportMenu
      }

    });

    $('#treecontainer').on("changed.jstree", function (e, node) {
      //himaaaaaa

      // if (angular.equals(node.action, 'select_node')) {
      //   orghierarchyVM.showSelected(node.node.original, true);
      // } else {
      //   //orghierarchyVM.showSelected(node.node.original, false);
      // }

    })

    $('#treecontainer').on('click', '.jstree-disabled', function (e, data) {
      debugger;
      var nodeModel = new Object();
      // e.target.style.color = 'blue';
      // var nodeId = e.target.id.split('_')[0];
      // if (disabledNodeSelctionId && disabledNodeSelctionId != '') {
      //     try {
      //         $("#" + disabledNodeSelctionId + "_anchor")[0].style.color = '';
      //     }
      //     catch (ex) {
      //     }
      // }
      // disabledNodeSelctionId = nodeId;

      // var a = $('#treecontainer').jstree(true).get_node('194, true')
      // console.log(a);
      var nodeId = e.currentTarget.id.split('_')[0];
      if (nodeId) {
        var jstreeDomModel = $('#treecontainer').jstree(true)._model.data;
        if (jstreeDomModel) {
          nodeModel = jstreeDomModel[nodeId].original;
        }
      }
//himaaa
      // if (nodeModel.id) {
      //   orghierarchyVM.showSelected(nodeModel, true);
      // }

    });

    // $("#treecontainer").bind(
    //     "select_node.jstree", function(evt, data){
    //     //selected node object: data.node;
    //     debugger;
    //     }
    // );
    // $("#treecontainer").bind(
    //     "deselect_node.jstree", function(evt, data){
    //     //selected node object: data.node;
    //     debugger;
    //     }
    // );

    $('#treecontainer').on('open_node.jstree', function (e, data) {
      console.log('event', e);
      console.log('event data', data);
      // orghierarchyService.getTreeDetails().then(function (response) {
      //        data.instance.create_node(data.node, [{ "id": 2, "text": "Child node 1", "children": true },{ "id": 3, "text": "Child node 2" }])
      //     // cb.call(this,
      //     //     ['Root 22', 'Root 2']);
      // })
    })
  }

}
