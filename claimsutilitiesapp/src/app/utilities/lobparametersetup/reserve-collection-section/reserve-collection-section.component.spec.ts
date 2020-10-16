import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReserveCollectionSectionComponent } from './reserve-collection-section.component';

describe('ReserveCollectionSectionComponent', () => {
  let component: ReserveCollectionSectionComponent;
  let fixture: ComponentFixture<ReserveCollectionSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReserveCollectionSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReserveCollectionSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
