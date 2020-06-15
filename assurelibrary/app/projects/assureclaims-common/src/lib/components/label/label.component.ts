import { Component, OnInit, Input, OnChanges, SimpleChanges, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'assureclaims-common-label',
  templateUrl: './label.component.html',
  styleUrls: ['./label.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class LabelComponent implements OnInit, OnChanges {
  @Input() text = '';
  constructor(private changeDetecorRef: ChangeDetectorRef) { }

  ngOnInit() {
  }

  ngOnChanges(change: SimpleChanges) {
    if (change.text !== undefined
      && (change.text.currentValue !== change.text.previousValue)) {
      this.changeDetecorRef.markForCheck();
    }
  }
}
