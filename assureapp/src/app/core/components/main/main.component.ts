import { Component, OnInit, HostBinding } from '@angular/core';
import { Router, ActivatedRoute, NavigationEnd } from '@angular/router';

@Component({
  selector: 'app-main',
  templateUrl: './main.component.html',
  styleUrls: ['./main.component.scss']
})
export class MainComponent implements OnInit {
  @HostBinding('attr.ngNoHost') noHost = '';
  routerIcon: any;
  previousState: string;
  constructor(router: Router, route: ActivatedRoute) {

  }

  ngOnInit() {
  }


}
