import { Router, ActivatedRoute } from '@angular/router';
import { MessageService, DxcConfirmationDialogService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
import { SupplementalDataService } from './../helper.service';
import { FormGroup, FormControl } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-supplementalfielddata-section',
  templateUrl: './supplementalfielddata-section.component.html',
  styleUrls: ['./supplementalfielddata-section.component.scss']
})
export class SupplementalfielddataSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any; 
  @Input() onLoad: boolean;
  tableList: any;
  isLoading = false;
  title: any;
  tableType: any;
  dataLoaded: boolean;
  isUpdatePermission: boolean;
  isFasEnabled: boolean;
  getTablesSubscription:Subscription;
  confirmDialogSubscription:Subscription;
  
  constructor(private helper: SupplementalDataService, private route: ActivatedRoute,
    private router: Router, private confirmationDialogService: DxcConfirmationDialogService,
	private config: ConfigurationsetupService,
	private messageService: MessageService) {
      this.dataLoaded = false;
      this.isUpdatePermission = false;
	  this.isFasEnabled = false;
  }

  ngOnInit() {

    this.tableType = this.route.snapshot.routeConfig.data.tabletype;
    this.title = this.route.snapshot.routeConfig.data.title;
    this.loadTableList();

	
	this.parentFormGroup.get('query').valueChanges.subscribe((val) => {
	
	this.parentFormGroup.markAsPristine();
        this.parentFormGroup.markAsUntouched();
     
    });

  }

  filterItem(value) {
    if (!value) {
      
    } 
    this.tableList = Object.assign([], this.tableList).filter(
      item => item.name.toLowerCase().indexOf(value.toLowerCase()) > -1
    )
  }

  applyFilter(filterValue: string) {
    this.tableList.filter = filterValue.trim().toLowerCase();
  }
   private loadTableList() {
	  this.getTablesSubscription = this.helper.getSettings(this.title).subscribe((response) => {
      this.isFasEnabled = response.enableFas;
      this.tableList = response._embedded.listrow;
      this.dataLoaded = true;
      if (response._options && response._options.links) {
        
        const filteredValue =  response._options.links.filter((x) => (x.rel.toLowerCase() === "save"));
        if (filteredValue.length > 0)
        {
          this.isUpdatePermission = true;
        }
      }
      

    });
   }
  
   

  

  deleteTable = (usertable, systable) => {
    const options = {
      title: this.config.configservice.Resources.confirmation?.description,
      message: this.config.configservice.Resources.confirmDeleteMsg?.description,
      cancelText: this.config.configservice.Resources.cancelButtonText?.description,
      confirmText: this.config.configservice.Resources.okayButtonText?.description,
      dialogwidth: '60vw'
    };
    this.confirmationDialogService.confirm(options);
    this.confirmDialogSubscription = this.confirmationDialogService.confirmed().subscribe((response) => {
      if (response) {
   this.helper.deleterAdminTable(usertable, systable).subscribe((response) => {
       if (response.msgStatus.msgStatusCd != undefined && response.msgStatus.msgStatusCd === 'Success') {
          this.parentFormGroup.markAsPristine();
          this.parentFormGroup.markAsUntouched();
          this.messageService.Success(this.resources.deleteSuccessMsg.description);
	  this.loadTableList();
		 
       }
 
     });
      }
    })
   }

  ngOnDestroy() {
	  if(this.getTablesSubscription != undefined)
	  {
		 this.getTablesSubscription.unsubscribe(); 
	  }
    
	if(this.confirmDialogSubscription != undefined)
	{
	   this.confirmDialogSubscription.unsubscribe();
	}
  } 

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      
    }

  }

}
