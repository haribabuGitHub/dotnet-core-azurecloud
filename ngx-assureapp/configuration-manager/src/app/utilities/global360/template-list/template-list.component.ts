import { Component, OnInit ,Output ,EventEmitter, Input} from '@angular/core';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { ConfigurationsetupService, DxcConfirmationDialogService, MessageService } from '@dxc-technology/halstack-angular';
import { Global360DataService } from './../helper.service';
import {​​​​​​​​ Router,ActivatedRoute}​​​​​​​​ from'@angular/router';

@Component({
  selector: 'app-template-list',
  templateUrl: './template-list.component.html',
  styleUrls: ['./template-list.component.scss'],
  providers: [Global360DataService]
})
export class TemplateListComponent implements OnInit {
  @Input() resources: any; 
  @Input() parentFormGroup: FormGroup;
  searchTerm = '';
  searchConfig = { separateWordSearch: false, exclude: ['mat-icon'] };
  tablelist : any;
  @Output() clickEvent = new EventEmitter<any>();

  constructor(public fb: FormBuilder,
    private global360DataService: Global360DataService,
    private config: ConfigurationsetupService,
    private confirmationDialogService: DxcConfirmationDialogService,
    private messageService: MessageService,
    private router: Router,
    private route: ActivatedRoute) {

  }

  ngOnInit() {
    this.getTemplateList();
  }

  getTemplateList(){
    this.global360DataService.getTemplateList().subscribe((response : any) =>
    {
      this.tablelist = response._embedded;
    }
    )
  }

  onEditButtonClick(selectedTemplate){
    const url = 'mappingTemplateSteps';
    this.router.navigate([url], {
      relativeTo: this.route, queryParams:
      {
        templateId: selectedTemplate.templateId
      }
    });

  }
  

  onDeleteButtonClick(template) {
    const options = {
      title: this.config.configservice.Resources.confirmation?.description,
      message: this.config.configservice.Resources.confirmDeleteMsg?.description,
      cancelText: this.config.configservice.Resources.cancelButtonText?.description,
      confirmText: this.config.configservice.Resources.okayButtonText?.description,
      dialogwidth: '60vw'
    };
    this.confirmationDialogService.confirm(options);
    this.confirmationDialogService.confirmed().subscribe((response) => {
      if (response) {
        this.global360DataService.deleteTemplate(template.templateId).subscribe(response => {
          if (response) {
            this.tablelist = this.tablelist.filter(x => x.templateId != template.templateId);
            this.messageService.Success(this.resources.deleteSuccessMsg.description);
          }
        })
      }
    });
  }
}
