import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ReadytoPrintSectionComponent } from './readyto-print-section.component';

describe('ReadytoPrintSectionComponent', () => {
  let component: ReadytoPrintSectionComponent;
  let fixture: ComponentFixture<ReadytoPrintSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ReadytoPrintSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ReadytoPrintSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
