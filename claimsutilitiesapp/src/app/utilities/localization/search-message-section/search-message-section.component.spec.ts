import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { SearchMessageSectionComponent } from './search-message-section.component';

describe('SearchMessageSectionComponent', () => {
  let component: SearchMessageSectionComponent;
  let fixture: ComponentFixture<SearchMessageSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ SearchMessageSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(SearchMessageSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
