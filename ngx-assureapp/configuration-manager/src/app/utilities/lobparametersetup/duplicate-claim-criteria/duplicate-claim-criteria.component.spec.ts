import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DuplicateClaimCriteriaComponent } from './duplicate-claim-criteria.component';

describe('DuplicateClaimCriteriaComponent', () => {
  let component: DuplicateClaimCriteriaComponent;
  let fixture: ComponentFixture<DuplicateClaimCriteriaComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DuplicateClaimCriteriaComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DuplicateClaimCriteriaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
