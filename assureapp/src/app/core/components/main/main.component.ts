import { CoreEvent } from './../../enums/core-event.enum';
import { SharedService } from './../../services/shared.service';
import { MatSidenav } from '@angular/material';
import { ResizeService } from './../../services/size-detector.service';
import { Component, OnInit, HostBinding, ViewChild } from '@angular/core';
import { Router, ActivatedRoute, NavigationEnd } from '@angular/router';
import { delay } from 'rxjs/operators';

@Component({
  selector: 'app-main',
  templateUrl: './main.component.html',
  styleUrls: ['./main.component.scss']
})
export class MainComponent implements OnInit {
  @HostBinding('attr.ngNoHost') noHost = '';
  @ViewChild('sidenav', { static: false }) sidenav: MatSidenav;

  size;
  routerIcon: any;
  previousState: string;
  mode = 'side';
  constructor(router: Router, route: ActivatedRoute,
    private sharedServiceEvent: SharedService, private resizeSvc: ResizeService) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        if (x > 2) {
          this.sidenav.open();
          this.mode = 'side';
        } else {
          this.mode = 'over';
          this.sidenav.close();
        }
      });

    this.sharedServiceEvent.getEvent().subscribe((coreEvent: CoreEvent) => {
      if (this.sidenav.opened) {
        this.sidenav.close();
      } else {
        this.sidenav.open();
      }
    });
  }

  ngOnInit() {
  }


}
