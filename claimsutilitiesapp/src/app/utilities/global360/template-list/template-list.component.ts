import { Component, OnInit ,Output ,EventEmitter, Input} from '@angular/core';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { Global360DataService } from './../helper.service';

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
  
  constructor(public fb: FormBuilder, private global360DataService: Global360DataService) { 
    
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
}
