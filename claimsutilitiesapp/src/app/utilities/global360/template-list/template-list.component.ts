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

  data: any = {
    "_embedded": [
        {
            "title": "test1",
            "_options": {
                "links": [
                    {
                        "rel": "template_get",
                        "method": "GET",
                        "schema": null,
                        "href": "http://localhost/ClaimsAPI/Global360/templates/1",
                        "title": "Get Template"
                    }
                ]
            },
            "templateId": 1,
            "externalId": "22",
            "rfe": null,
            "mapping": null
        },
        {
            "title": "test2",
            "_options": {
                "links": [
                    {
                        "rel": "template_get",
                        "method": "GET",
                        "schema": null,
                        "href": "http://localhost/ClaimsAPI/Global360/templates/3",
                        "title": "Get Template"
                    }
                ]
            },
            "templateId": 3,
            "externalId": "22",
            "rfe": null,
            "mapping": null
        },
        {
            "title": "test3",
            "_options": {
                "links": [
                    {
                        "rel": "template_get",
                        "method": "GET",
                        "schema": null,
                        "href": "http://localhost/ClaimsAPI/Global360/templates/4",
                        "title": "Get Template"
                    }
                ]
            },
            "templateId": 4,
            "externalId": "22",
            "rfe": null,
            "mapping": null
        }
    ],
    "_links": {
        "self": {
            "href": "http://localhost/ClaimsAPI/Global360/templates"
        }
    }
}
  constructor(public fb: FormBuilder, private global360DataService: Global360DataService) { 
  }

  ngOnInit() {
    this.tablelist = this.data._embedded;
  }
}
