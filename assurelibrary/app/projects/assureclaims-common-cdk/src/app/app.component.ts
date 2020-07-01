import { AppService } from './app-service.service';
import { HttpcallService } from './../../../assureclaims-common/src/lib/services/httpconfiguration/httpcall.service';
import { Component, OnInit } from '@angular/core';
declare var $: any;

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {
  title = 'assureclaims-common-cdk';

  constructor(private uxapicall: AppService) {

  }

  ngOnInit(): void {

  }



}
