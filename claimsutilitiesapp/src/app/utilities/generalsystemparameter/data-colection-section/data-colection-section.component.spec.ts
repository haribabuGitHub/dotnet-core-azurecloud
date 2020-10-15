import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { DataColectionSectionComponent } from './data-colection-section.component';

describe('DataColectionSectionComponent', () => {
  let component: DataColectionSectionComponent;
  let fixture: ComponentFixture<DataColectionSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ DataColectionSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(DataColectionSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
