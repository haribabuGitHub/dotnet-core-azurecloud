import { MessageService, DxcResizeService } from '@dxc-technology/halstack-angular';
import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { List } from 'immutable';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { EventEmitter } from 'protractor';
import { delay } from 'rxjs/operators';
import { SupplementalDataService } from './helper.service';
import { ActivatedRoute } from '@angular/router';
import { Subscription } from 'rxjs';



@Component({
  selector: 'app-supplementaldata',
  templateUrl: './supplementaldata.component.html',
  styleUrls: ['./supplementaldata.component.scss'],
  providers: [SupplementalDataService]
})
export class SupplementaldataComponent implements OnInit {
  resources: any;
  isDivVisible = false;
  title: any;
  visible = false;
  size;
  hideSection = false;
  searchTerm = '';
  searchConfig = { separateWordSearch: false };
  pageId: number;
  
  public claimsForm: FormGroup;

  constructor(private fb: FormBuilder, private helper: SupplementalDataService,
    private messageService: MessageService, private route: ActivatedRoute,
    private resizeSvc: DxcResizeService) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.size = x;
        if (x > 2) {
          this.hideSection = false;
        } else {
          this.hideSection = true;
        }
      });

    this.title = this.route.snapshot.routeConfig.data.title;
  }

  ngOnInit() {

    this.claimsForm = this.helper.createFormBuilder();
    this.pageId = this.helper.getPageId(this.title);
    this.helper.getResource(this.pageId).subscribe((response) => {
      this.resources = response._embedded.pageResources;
      this.bindControlOptions(this.resources);
    });


    this.visible = true;
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }

  selectedSection = (item) => {
    this.searchTerm = '';
    if (this.size < 2) { this.hideSection = true; }
    const value = this.searchTerm;
    this.searchTerm = '';
    setTimeout(() => {
      this.searchTerm = value;
    }, 0);
  }

  bindControlOptions = (resource: { [key: string]: string }) => {

  }

}
