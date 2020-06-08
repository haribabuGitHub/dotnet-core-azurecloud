import { Component, OnInit, Input, Output, EventEmitter, forwardRef, SimpleChanges } from '@angular/core';
import { Subscription } from 'rxjs';
import { LoaderService } from '../../services/spinner/loader.service';
import { LoaderState } from './spinner.interface';

@Component({
  selector: 'assureclaims-common-spinner',
  templateUrl: './assurespinner.component.html',
  styleUrls: ['./assurespinner.component.scss']
  // changeDetection: ChangeDetectionStrategy.OnPush
})
export class AssurespinnerComponent implements OnInit {
  show = false;
  type = 'indeterminate';
  @Input() theme = 'light';
  @Input() value: number;
  @Input() label: string;
  @Input() showValue = false;
  @Input() overlay: boolean;
  @Input() mode = 'large';
  @Input() margin: any;

  private subscription: Subscription;
  constructor(
    private loaderService: LoaderService
  ) { }
  ngOnInit() {
    this.subscription = this.loaderService.loaderState
      .subscribe((state: LoaderState) => {
        this.show = state.show;
        //     this.changeDetectionRef.markForCheck();
      });
  }
  // ngOnDestroy() {
  //   this.changeDetectionRef.detach();
  //   this.subscription.unsubscribe();
  // }
}
