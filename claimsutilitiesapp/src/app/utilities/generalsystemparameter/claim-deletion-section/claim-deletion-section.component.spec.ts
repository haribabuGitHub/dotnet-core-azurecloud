import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ClaimDeletionSectionComponent } from './claim-deletion-section.component';

describe('ClaimDeletionSectionComponent', () => {
  let component: ClaimDeletionSectionComponent;
  let fixture: ComponentFixture<ClaimDeletionSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ClaimDeletionSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ClaimDeletionSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
