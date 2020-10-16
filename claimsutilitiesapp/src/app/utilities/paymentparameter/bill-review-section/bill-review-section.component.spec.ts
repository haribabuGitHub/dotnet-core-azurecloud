import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { BillReviewSectionComponent } from './bill-review-section.component';

describe('BillReviewSectionComponent', () => {
  let component: BillReviewSectionComponent;
  let fixture: ComponentFixture<BillReviewSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ BillReviewSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(BillReviewSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
