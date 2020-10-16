import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DistributionTypeSectionComponent } from './distribution-type-section.component';

describe('DistributionTypeSectionComponent', () => {
  let component: DistributionTypeSectionComponent;
  let fixture: ComponentFixture<DistributionTypeSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DistributionTypeSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DistributionTypeSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
